@echo off
REM Automated Test Script for Login and Edit Access

echo.
echo ========================================
echo AUTOMATED TEST: Login and Edit Access
echo ========================================
echo.

REM Test 1: Login
echo [TEST 1] Login with Email
curl -X POST https://localhost:44321/api/login ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"ambu123@gmail.com\",\"password\":\"12341234\"}" ^
  -k

echo.
echo.
echo TEST COMPLETE
echo ========================================
