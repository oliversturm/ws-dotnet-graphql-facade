#!/bin/bash

# Wait 60 seconds for SQL Server to start up by ensuring that
# calling sqlcmd does not return an error code, which will ensure that sqlcmd is accessible
# and that system and user databases return "0" which means all databases are in an "online" state
# https://docs.microsoft.com/en-us/sql/relational-databases/system-catalog-views/sys-databases-transact-sql?view=sql-server-2022

DBSTATUS=1
ERRCODE=1
i=0

# Version 18 of the driver made encryption the default, which is a rather
# pointless idea for a tool that communicates with the server within the same container.
# This post suggests adding -C to trust automatically.
# https://techcommunity.microsoft.com/t5/sql-server-blog/odbc-driver-18-0-for-sql-server-released/ba-p/3169228
# But the image description prefers using -No where the o makes encryption optional.
# https://mcr.microsoft.com/en-us/product/mssql/server/about

sqlcmd() {
  local cmd=("/opt/mssql-tools18/bin/sqlcmd" "-No" "-S" "localhost" "-U" "sa" "-P" "$MSSQL_SA_PASSWORD" "$@")
  "${cmd[@]}"
}

while [[ ($DBSTATUS -ne 0 || $ERRCODE -ne 0) && $i -lt 60 ]]; do
	((i++))
	# use short timeout for this check call
	DBSTATUS=$(sqlcmd -h -1 -t 1 -Q "SET NOCOUNT ON; Select SUM(state) from sys.databases")
	ERRCODE=$?
	sleep 1
done

if [[ $DBSTATUS -ne 0 || $ERRCODE -ne 0 ]]; then
	echo "SQL Server took more than 60 seconds to start up or one or more databases are not in an ONLINE state"
	exit 1
fi

BASENAME=OriginalDatabase
DBEXISTS=$(sqlcmd -h -1 -Q "IF EXISTS (SELECT name FROM sys.databases WHERE name = '$BASENAME') PRINT 'EXISTS';")

# Check that the database does not exist yet. Just use the main base name for this, no detailed check.

if [[ ! "$DBEXISTS" =~ EXISTS ]] ; then
  echo "Database does not exist, checking for backup..."

  BAK=$(echo /backup/*$BASENAME.bak | cut -d ' ' -f 1)
	
  if [[ -f "$BAK" ]] ; then
    echo "Restoring database '$BAK'"
		sqlcmd \
				-b \
				<<SQL
RESTORE DATABASE [$BASENAME]
  FROM DISK = N'${BAK}'
  WITH MOVE N'${BASENAME}'
       TO N'/var/opt/mssql/data/${BASENAME}.mdf',
       MOVE N'${BASENAME}_log'
       TO N'/var/opt/mssql/data/${BASENAME}.ldf';
GO
SQL

    echo "Database restored."

  else
    echo "No backup file found, not restoring database."
  fi
else
  echo "Database exists, not restoring."
fi
