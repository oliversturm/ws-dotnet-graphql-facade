FROM mcr.microsoft.com/mssql/server:2022-CU15-ubuntu-22.04

USER root

RUN apt-get update && apt-get install -y dos2unix

WORKDIR /usr/scripts
COPY scripts /usr/scripts

RUN chmod +x /usr/scripts/entrypoint.sh
RUN chmod +x /usr/scripts/restore.sh
RUN dos2unix /usr/scripts/entrypoint.sh
RUN dos2unix /usr/scripts/restore.sh
RUN chown -R mssql:root /usr/scripts

# This is where we expect a backup file to live if we are going
# to restore it as part of the startup process.
RUN mkdir /backup && chown mssql /backup
VOLUME /backup

USER mssql

ENTRYPOINT ["/usr/scripts/entrypoint.sh"]
