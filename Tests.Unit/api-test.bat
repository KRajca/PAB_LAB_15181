@echo off
setlocal enabledelayedexpansion
set BASE_URL=http://localhost:5001/api

REM Logowanie
for /f "delims=" %%A in ('powershell -NoProfile -Command "(Invoke-RestMethod -Method Post -Uri '%BASE_URL%/auth/login' -Body (ConvertTo-Json @{username='superadmin'; password='Sadmin!2025'}) -ContentType 'application/json').token"') do set ADMIN_TOKEN=%%A
for /f "delims=" %%A in ('powershell -NoProfile -Command "(Invoke-RestMethod -Method Post -Uri '%BASE_URL%/auth/login' -Body (ConvertTo-Json @{username='instructor'; password='TeachMe#1'}) -ContentType 'application/json').token"') do set INSTR_TOKEN=%%A
for /f "delims=" %%A in ('powershell -NoProfile -Command "(Invoke-RestMethod -Method Post -Uri '%BASE_URL%/auth/login' -Body (ConvertTo-Json @{username='student01'; password='Stud!2025'}) -ContentType 'application/json').token"') do set STUD_TOKEN=%%A

REM --- Autoryzacja ---
echo [401] Dodaj studenta bez tokena:
curl -s -o nul -w "%%{http_code}\n" -X POST %BASE_URL%/student -H "Content-Type: application/json" -d "{\"firstName\":\"Anon\",\"lastName\":\"Ymous\",\"birthDate\":\"2000-01-01\"}"

echo [403] Dodaj studenta jako instruktor:
curl -s -o nul -w "%%{http_code}\n" -X POST %BASE_URL%/student -H "Authorization: Bearer %INSTR_TOKEN%" -H "Content-Type: application/json" -d "{\"firstName\":\"Instruktor\",\"lastName\":\"Test\",\"birthDate\":\"2000-01-01\"}"

echo [403] Dodaj studenta jako student:
curl -s -o nul -w "%%{http_code}\n" -X POST %BASE_URL%/student -H "Authorization: Bearer %STUD_TOKEN%" -H "Content-Type: application/json" -d "{\"firstName\":\"Student\",\"lastName\":\"Test\",\"birthDate\":\"2000-01-01\"}"

REM --- Walidacja ---
echo [400] Dodaj kurs bez tytulu:
curl -s -o nul -w "%%{http_code}\n" -X POST %BASE_URL%/course -H "Authorization: Bearer %ADMIN_TOKEN%" -H "Content-Type: application/json" -d "{\"description\":\"Brak tytulu\"}"

echo [400] Dodaj studenta bez nazwiska:
curl -s -o nul -w "%%{http_code}\n" -X POST %BASE_URL%/student -H "Authorization: Bearer %ADMIN_TOKEN%" -H "Content-Type: application/json" -d "{\"firstName\":\"BrakNazwiska\",\"birthDate\":\"2000-01-01\"}"

REM --- CRUD ---
echo Dodaj studenta jako admin...
for /f "delims=" %%A in ('curl -s -X POST %BASE_URL%/student -H "Authorization: Bearer %ADMIN_TOKEN%" -H "Content-Type: application/json" -d "{\"firstName\":\"Jakub\",\"lastName\":\"Kebab\",\"birthDate\":\"2000-01-01\"}" ^| powershell -NoProfile -Command "($input | ConvertFrom-Json).id"') do set STUDENT_ID=%%A

echo Dodaj kurs jako admin...
for /f "delims=" %%A in ('curl -s -X POST %BASE_URL%/course -H "Authorization: Bearer %ADMIN_TOKEN%" -H "Content-Type: application/json" -d "{\"title\":\"GraphQL\",\"description\":\"Wprowadzenie do GraphQL\"}" ^| powershell -NoProfile -Command "($input | ConvertFrom-Json).id"') do set COURSE_ID=%%A

echo Pobierz studenta:
curl -s -X GET %BASE_URL%/student/%STUDENT_ID% -H "Authorization: Bearer %ADMIN_TOKEN%"

echo Pobierz kurs:
curl -s -X GET %BASE_URL%/course/%COURSE_ID% -H "Authorization: Bearer %ADMIN_TOKEN%"

echo Aktualizuj studenta:
curl -s -X PUT %BASE_URL%/student/%STUDENT_ID% -H "Authorization: Bearer %ADMIN_TOKEN%" -H "Content-Type: application/json" -d "{\"id\":\"%STUDENT_ID%\",\"firstName\":\"Jakub\",\"lastName\":\"Kebabowski\",\"birthDate\":\"2000-01-01\"}"

echo Aktualizuj kurs:
curl -s -X PUT %BASE_URL%/course/%COURSE_ID% -H "Authorization: Bearer %ADMIN_TOKEN%" -H "Content-Type: application/json" -d "{\"id\":\"%COURSE_ID%\",\"title\":\"GraphQL Advanced\",\"description\":\"Zaawansowane GraphQL\"}"

echo Zapisz studenta na kurs...
for /f "delims=" %%A in ('curl -s -X POST %BASE_URL%/enrollment -H "Authorization: Bearer %ADMIN_TOKEN%" -H "Content-Type: application/json" -d "{\"studentId\":\"%STUDENT_ID%\",\"courseId\":\"%COURSE_ID%\",\"enrolledAt\":\"2025-06-18T22:30:00Z\"}" ^| powershell -NoProfile -Command "($input | ConvertFrom-Json).id"') do set ENROLL_ID=%%A

echo [Błąd] Podwójny zapis na kurs:
curl -s -o nul -w "%%{http_code}\n" -X POST %BASE_URL%/enrollment -H "Authorization: Bearer %ADMIN_TOKEN%" -H "Content-Type: application/json" -d "{\"studentId\":\"%STUDENT_ID%\",\"courseId\":\"%COURSE_ID%\",\"enrolledAt\":\"2025-06-18T22:30:00Z\"}"

echo Pobierz enrollment:
curl -s -X GET %BASE_URL%/enrollment/%ENROLL_ID% -H "Authorization: Bearer %ADMIN_TOKEN%"

echo [404] Pobierz nieistniejacy enrollment:
curl -s -o nul -w "%%{http_code}\n" -X GET %BASE_URL%/enrollment/00000000-0000-0000-0000-000000000000 -H "Authorization: Bearer %ADMIN_TOKEN%"

echo Usun enrollment:
curl -s -X DELETE %BASE_URL%/enrollment/%ENROLL_ID% -H "Authorization: Bearer %ADMIN_TOKEN%"

echo [404] Usun nieistniejacy enrollment:
curl -s -o nul -w "%%{http_code}\n" -X DELETE %BASE_URL%/enrollment/00000000-0000-0000-0000-000000000000 -H "Authorization: Bearer %ADMIN_TOKEN%"

echo Usun studenta:
curl -s -X DELETE %BASE_URL%/student/%STUDENT_ID% -H "Authorization: Bearer %ADMIN_TOKEN%"

echo Usun kurs:
curl -s -X DELETE %BASE_URL%/course/%COURSE_ID% -H "Authorization: Bearer %ADMIN_TOKEN%"

echo [404] Usun nieistniejacego studenta:
curl -s -o nul -w "%%{http_code}\n" -X DELETE %BASE_URL%/student/00000000-0000-0000-0000-000000000000 -H "Authorization: Bearer %ADMIN_TOKEN%"

echo [404] Usun nieistniejacy kurs:
curl -s -o nul -w "%%{http_code}\n" -X DELETE %BASE_URL%/course/00000000-0000-0000-0000-000000000000 -H "Authorization: Bearer %ADMIN_TOKEN%"

echo Test zakonczony.
pause
