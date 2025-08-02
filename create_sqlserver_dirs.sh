#!/bin/bash

mkdir -p ./mssql/data
mkdir -p ./mssql/log
mkdir -p ./mssql/backup

sudo chown -R 10001:0 mssql/
sudo chmod -R 775 mssql/