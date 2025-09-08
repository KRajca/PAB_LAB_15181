#!/bin/bash

BASE_URL="http://localhost:5001/api"
LOGIN() {
  local USER="$1"
  local PASS="$2"
  curl -s -X POST "$BASE_URL/auth/login" \
    -H "Content-Type: application/json" \
    -d "{\"username\":\"$USER\",\"password\":\"$PASS\"}"
}

get_token() {
  echo "$1" | jq -r '.token' 2>/dev/null || echo ""
}

# Logowanie
ADMIN_RESP=$(LOGIN "superadmin" "Sadmin!2025")
ADMIN_TOKEN=$(get_token "$ADMIN_RESP")
INSTR_RESP=$(LOGIN "instructor" "TeachMe#1")
INSTR_TOKEN=$(get_token "$INSTR_RESP")
STUD_RESP=$(LOGIN "student01" "Stud!2025")
STUD_TOKEN=$(get_token "$STUD_RESP")

# --- Autoryzacja ---
echo "[401] Dodaj studenta bez tokena:"
curl -s -o /dev/null -w "%{http_code}\n" -X POST "$BASE_URL/student" -H "Content-Type: application/json" -d '{"firstName":"Anon","lastName":"Ymous","birthDate":"2000-01-01"}'

echo "[403] Dodaj studenta jako instruktor:"
curl -s -o /dev/null -w "%{http_code}\n" -X POST "$BASE_URL/student" -H "Authorization: Bearer $INSTR_TOKEN" -H "Content-Type: application/json" -d '{"firstName":"Instruktor","lastName":"Test","birthDate":"2000-01-01"}'

echo "[403] Dodaj studenta jako student:"
curl -s -o /dev/null -w "%{http_code}\n" -X POST "$BASE_URL/student" -H "Authorization: Bearer $STUD_TOKEN" -H "Content-Type: application/json" -d '{"firstName":"Student","lastName":"Test","birthDate":"2000-01-01"}'

# --- Walidacja ---
echo "[400] Dodaj kurs bez tytułu:"
curl -s -o /dev/null -w "%{http_code}\n" -X POST "$BASE_URL/course" -H "Authorization: Bearer $ADMIN_TOKEN" -H "Content-Type: application/json" -d '{"description":"Brak tytulu"}'

echo "[400] Dodaj studenta bez nazwiska:"
curl -s -o /dev/null -w "%{http_code}\n" -X POST "$BASE_URL/student" -H "Authorization: Bearer $ADMIN_TOKEN" -H "Content-Type: application/json" -d '{"firstName":"BrakNazwiska","birthDate":"2000-01-01"}'

# --- CRUD ---
echo "Dodaj studenta jako admin..."
STUDENT_RESP=$(curl -s -X POST "$BASE_URL/student" -H "Authorization: Bearer $ADMIN_TOKEN" -H "Content-Type: application/json" -d '{"firstName":"Jakub","lastName":"Kebab","birthDate":"2000-01-01"}')
STUDENT_ID=$(echo "$STUDENT_RESP" | jq -r '.id')

echo "Dodaj kurs jako admin..."
COURSE_RESP=$(curl -s -X POST "$BASE_URL/course" -H "Authorization: Bearer $ADMIN_TOKEN" -H "Content-Type: application/json" -d '{"title":"GraphQL","description":"Wprowadzenie do GraphQL"}')
COURSE_ID=$(echo "$COURSE_RESP" | jq -r '.id')

# Pobierz pojedynczego studenta/kurs
echo "Pobierz studenta:"
curl -s -X GET "$BASE_URL/student/$STUDENT_ID" -H "Authorization: Bearer $ADMIN_TOKEN" | jq

echo "Pobierz kurs:"
curl -s -X GET "$BASE_URL/course/$COURSE_ID" -H "Authorization: Bearer $ADMIN_TOKEN" | jq

# Aktualizuj studenta/kurs
echo "Aktualizuj studenta:"
curl -s -X PUT "$BASE_URL/student/$STUDENT_ID" -H "Authorization: Bearer $ADMIN_TOKEN" -H "Content-Type: application/json" -d '{"id":"'$STUDENT_ID'","firstName":"Jakub","lastName":"Kebabowski","birthDate":"2000-01-01"}'

echo "Aktualizuj kurs:"
curl -s -X PUT "$BASE_URL/course/$COURSE_ID" -H "Authorization: Bearer $ADMIN_TOKEN" -H "Content-Type: application/json" -d '{"id":"'$COURSE_ID'","title":"GraphQL Advanced","description":"Zaawansowane GraphQL"}'

# --- Enrollment ---
echo "Zapisz studenta na kurs..."
ENROLL_RESP=$(curl -s -X POST "$BASE_URL/enrollment" -H "Authorization: Bearer $ADMIN_TOKEN" -H "Content-Type: application/json" -d '{"studentId":"'$STUDENT_ID'","courseId":"'$COURSE_ID'","enrolledAt":"'$(date -Iseconds)'"}')
ENROLL_ID=$(echo "$ENROLL_RESP" | jq -r '.id')

echo "[Błąd] Podwójny zapis na kurs:"
curl -s -o /dev/null -w "%{http_code}\n" -X POST "$BASE_URL/enrollment" -H "Authorization: Bearer $ADMIN_TOKEN" -H "Content-Type: application/json" -d '{"studentId":"'$STUDENT_ID'","courseId":"'$COURSE_ID'","enrolledAt":"'$(date -Iseconds)'"}'

# Pobierz enrollment
echo "Pobierz enrollment:"
curl -s -X GET "$BASE_URL/enrollment/$ENROLL_ID" -H "Authorization: Bearer $ADMIN_TOKEN" | jq

echo "[404] Pobierz nieistniejący enrollment:"
curl -s -o /dev/null -w "%{http_code}\n" -X GET "$BASE_URL/enrollment/00000000-0000-0000-0000-000000000000" -H "Authorization: Bearer $ADMIN_TOKEN"

# Usuń enrollment
echo "Usuń enrollment:"
curl -s -X DELETE "$BASE_URL/enrollment/$ENROLL_ID" -H "Authorization: Bearer $ADMIN_TOKEN"

echo "[404] Usuń nieistniejący enrollment:"
curl -s -o /dev/null -w "%{http_code}\n" -X DELETE "$BASE_URL/enrollment/00000000-0000-0000-0000-000000000000" -H "Authorization: Bearer $ADMIN_TOKEN"

# Usuń studenta/kurs
echo "Usuń studenta:"
curl -s -X DELETE "$BASE_URL/student/$STUDENT_ID" -H "Authorization: Bearer $ADMIN_TOKEN"

echo "Usuń kurs:"
curl -s -X DELETE "$BASE_URL/course/$COURSE_ID" -H "Authorization: Bearer $ADMIN_TOKEN"

echo "[404] Usuń nieistniejącego studenta:"
curl -s -o /dev/null -w "%{http_code}\n" -X DELETE "$BASE_URL/student/00000000-0000-0000-0000-000000000000" -H "Authorization: Bearer $ADMIN_TOKEN"

echo "[404] Usuń nieistniejący kurs:"
curl -s -o /dev/null -w "%{http_code}\n" -X DELETE "$BASE_URL/course/00000000-0000-0000-0000-000000000000" -H "Authorization: Bearer $ADMIN_TOKEN"

echo "Test zakończony."
