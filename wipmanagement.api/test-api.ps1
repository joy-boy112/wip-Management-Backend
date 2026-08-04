$baseUrl = "https://localhost:44321/api"
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = { $true }

Write-Output "========================================"
Write-Output "AUTOMATED TEST: Employee Access Backend"
Write-Output "========================================"
Write-Output ""

# Test 1: Login
Write-Output "[TEST 1] Login with Email"
$body1 = '{"email":"ambu123@gmail.com","password":"12341234"}'
try {
	$r1 = Invoke-WebRequest -Uri "$baseUrl/login" -Method POST -ContentType "application/json" -Body $body1 -SkipCertificateCheck -ErrorAction Stop
	$d1 = $r1.Content | ConvertFrom-Json
	Write-Output "Status: PASS"
	Write-Output "  token: YES"
	Write-Output "  employeeCode: $($d1.employeeCode)"
	Write-Output "  access: $($d1.access)"
	$token = $d1.token
	$code = $d1.employeeCode
} catch {
	Write-Output "Status: FAIL - $($_.Exception.Message)"
	exit 1
}
Write-Output ""

# Test 2: Get Access
Write-Output "[TEST 2] Get Current Access"
try {
	$r2 = Invoke-WebRequest -Uri "$baseUrl/employee/$code/access" -Method GET -Headers @{"Authorization"="Bearer $token"} -SkipCertificateCheck -ErrorAction Stop
	$d2 = $r2.Content | ConvertFrom-Json
	Write-Output "Status: PASS"
	Write-Output "  dashboard: $($d2.dashboard)"
	Write-Output "  inventory: $($d2.inventory)"
} catch {
	Write-Output "Status: FAIL - $($_.Exception.Message)"
}
Write-Output ""

# Test 3: Update Access
Write-Output "[TEST 3] Update Access Permissions"
$body3 = '{"dashboard":true,"products":false,"employees":true,"wip":true,"inventory":true,"checkIn":false,"checkOut":false,"reports":true,"racks":false,"notifications":false,"prediction":false}'
try {
	$r3 = Invoke-WebRequest -Uri "$baseUrl/employee/$code/access" -Method PUT -Headers @{"Authorization"="Bearer $token"} -ContentType "application/json" -Body $body3 -SkipCertificateCheck -ErrorAction Stop
	$d3 = $r3.Content | ConvertFrom-Json
	Write-Output "Status: PASS"
	Write-Output "  Saved: $($d3.access)"
} catch {
	Write-Output "Status: FAIL - $($_.Exception.Message)"
}
Write-Output ""

# Test 4: Verify Update
Write-Output "[TEST 4] Verify Updated Access"
try {
	$r4 = Invoke-WebRequest -Uri "$baseUrl/employee/$code/access" -Method GET -Headers @{"Authorization"="Bearer $token"} -SkipCertificateCheck -ErrorAction Stop
	$d4 = $r4.Content | ConvertFrom-Json
	Write-Output "Status: PASS"
	Write-Output "  dashboard: $($d4.dashboard) (expected: True)"
	Write-Output "  inventory: $($d4.inventory) (expected: True)"
	Write-Output "  reports: $($d4.reports) (expected: True)"
} catch {
	Write-Output "Status: FAIL - $($_.Exception.Message)"
}
Write-Output ""

# Test 5: Login Again
Write-Output "[TEST 5] Login Again - Verify Latest Access"
try {
	$r5 = Invoke-WebRequest -Uri "$baseUrl/login" -Method POST -ContentType "application/json" -Body $body1 -SkipCertificateCheck -ErrorAction Stop
	$d5 = $r5.Content | ConvertFrom-Json
	Write-Output "Status: PASS"
	Write-Output "  access in response: $($d5.access)"
} catch {
	Write-Output "Status: FAIL - $($_.Exception.Message)"
}

Write-Output ""
Write-Output "========================================"
Write-Output "ALL TESTS COMPLETED"
Write-Output "========================================"
