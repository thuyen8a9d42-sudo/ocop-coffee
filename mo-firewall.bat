@echo off
echo Mo firewall cho port 5006...
netsh advfirewall firewall add rule name="OCOP COFFEE Web" dir=in action=allow protocol=TCP localport=5006
echo.
echo Hoan tat! Dien thoai gio co the truy cap qua http://192.168.1.19:5006
pause
