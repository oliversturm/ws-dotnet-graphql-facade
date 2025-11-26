#!/bin/bash

# Start the script to create the DB and user
/usr/scripts/restore.sh &

# Start SQL Server
/opt/mssql/bin/sqlservr
