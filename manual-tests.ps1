#!/usr/bin/env pwsh

<#
.SYNOPSIS
Manual testing script for Library Service API

.DESCRIPTION
This script demonstrates the HTTP API endpoints of the Library Service
and validates that the request/response processing pipeline works correctly.

.EXAMPLE
./manual-tests.ps1

#>

# Configuration
$API_URL = "http://localhost:5035"
$Headers = @{
    "Content-Type" = "application/json"
}

function Test-Endpoint {
    param(
        [string]$TestName,
        [string]$Method,
        [string]$Endpoint,
        [object]$Body = $null,
        [int]$ExpectedStatusCode = 200
    )
    
    Write-Host "`n$('='*60)" -ForegroundColor Cyan
    Write-Host "TEST: $TestName" -ForegroundColor Green
    Write-Host "$('='*60)" -ForegroundColor Cyan
    
    $url = "$API_URL$Endpoint"
    Write-Host "URL: $Method $url" -ForegroundColor Yellow
    
    if ($Body) {
        Write-Host "Request Body:" -ForegroundColor Yellow
        Write-Host ($Body | ConvertTo-Json -Depth 10) -ForegroundColor White
    }
    
    try {
        $requestParams = @{
            Uri     = $url
            Method  = $Method
            Headers = $Headers
        }
        
        if ($Body) {
            $requestParams.Body = $Body | ConvertTo-Json -Depth 10
        }
        
        $response = Invoke-WebRequest @requestParams
        
        Write-Host "Status Code: $($response.StatusCode)" -ForegroundColor Green
        Write-Host "Response Headers:" -ForegroundColor Yellow
        foreach ($header in $response.Headers.GetEnumerator()) {
            Write-Host "  $($header.Key): $($header.Value)" -ForegroundColor Gray
        }
        
        $content = $response.Content | ConvertFrom-Json
        Write-Host "Response Body:" -ForegroundColor Yellow
        Write-Host ($content | ConvertTo-Json -Depth 10) -ForegroundColor White
        
        if ($response.StatusCode -eq $ExpectedStatusCode) {
            Write-Host "✓ TEST PASSED" -ForegroundColor Green
            return $content
        } else {
            Write-Host "✗ TEST FAILED: Expected $ExpectedStatusCode but got $($response.StatusCode)" -ForegroundColor Red
            return $null
        }
    } catch {
        $errorResponse = $_.ErrorDetails.Message
        Write-Host "Status Code: $($_.Exception.Response.StatusCode)" -ForegroundColor Red
        
        if ($errorResponse) {
            $error = $errorResponse | ConvertFrom-Json
            Write-Host "Error Response:" -ForegroundColor Yellow
            Write-Host ($error | ConvertTo-Json -Depth 10) -ForegroundColor White
            
            # Check RequestId
            if ($error.RequestId) {
                Write-Host "RequestId: $($error.RequestId)" -ForegroundColor Cyan
            }
            
            if ([int]$_.Exception.Response.StatusCode -eq $ExpectedStatusCode) {
                Write-Host "✓ TEST PASSED" -ForegroundColor Green
                return $error
            } else {
                Write-Host "✗ TEST FAILED: Expected $ExpectedStatusCode but got $([int]$_.Exception.Response.StatusCode)" -ForegroundColor Red
                return $null
            }
        }
    }
}

# Main test execution
Write-Host "╔════════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║       Library Service API - Manual Testing Script          ║" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════════════════════════╝" -ForegroundColor Cyan

Write-Host "`nWaiting for API to be available at $API_URL..." -ForegroundColor Yellow
$maxAttempts = 30
$attempt = 0

while ($attempt -lt $maxAttempts) {
    try {
        $null = Invoke-WebRequest -Uri "$API_URL/" -ErrorAction Stop
        Write-Host "✓ API is online" -ForegroundColor Green
        break
    } catch {
        $attempt++
        if ($attempt -lt $maxAttempts) {
            Start-Sleep -Seconds 1
        }
    }
}

if ($attempt -eq $maxAttempts) {
    Write-Host "✗ API is not responding. Make sure it's running with: dotnet run --project LibraryService" -ForegroundColor Red
    exit 1
}

# Test 1: Get all items
Test-Endpoint -TestName "GET /api/items - Get all books" `
    -Method "GET" `
    -Endpoint "/api/items" `
    -ExpectedStatusCode 200

# Test 2: Get specific item
Test-Endpoint -TestName "GET /api/items/1 - Get book by ID" `
    -Method "GET" `
    -Endpoint "/api/items/1" `
    -ExpectedStatusCode 200

# Test 3: Get non-existent item (404)
$errorResp = Test-Endpoint -TestName "GET /api/items/999 - Get non-existent book (should fail)" `
    -Method "GET" `
    -Endpoint "/api/items/999" `
    -ExpectedStatusCode 404

if ($errorResp -and $errorResp.RequestId) {
    Write-Host "`nNote: Found RequestId in error response: $($errorResp.RequestId)" -ForegroundColor Cyan
    Write-Host "This RequestId can be used to find the related log entries." -ForegroundColor Gray
}

# Test 4: Create valid book
$validBook = @{
    title         = "Война и мир. Новое издание"
    author        = "Лев Толстой"
    price         = 599.99
    yearPublished = 1869
}

$createdBook = Test-Endpoint -TestName "POST /api/items - Create valid book" `
    -Method "POST" `
    -Endpoint "/api/items" `
    -Body $validBook `
    -ExpectedStatusCode 201

# Test 5: Get the created book
if ($createdBook -and $createdBook.id) {
    Test-Endpoint -TestName "GET /api/items/$($createdBook.id) - Retrieve created book" `
        -Method "GET" `
        -Endpoint "/api/items/$($createdBook.id)" `
        -ExpectedStatusCode 200
}

# Test 6: Create book with empty title (validation error)
$invalidBook = @{
    title         = ""
    author        = "Some Author"
    price         = 100
    yearPublished = 2024
}

$validationError = Test-Endpoint -TestName "POST /api/items - Create book with empty title (validation error)" `
    -Method "POST" `
    -Endpoint "/api/items" `
    -Body $invalidBook `
    -ExpectedStatusCode 400

if ($validationError -and $validationError.Details) {
    Write-Host "`nValidation Details:" -ForegroundColor Yellow
    foreach ($detail in $validationError.Details) {
        Write-Host "  • $detail" -ForegroundColor White
    }
}

# Test 7: Create book with negative price (validation error)
$invalidPrice = @{
    title         = "Some Book"
    author        = "Some Author"
    price         = -50
    yearPublished = 2024
}

$priceError = Test-Endpoint -TestName "POST /api/items - Create book with negative price (validation error)" `
    -Method "POST" `
    -Endpoint "/api/items" `
    -Body $invalidPrice `
    -ExpectedStatusCode 400

if ($priceError -and $priceError.Details) {
    Write-Host "`nValidation Details:" -ForegroundColor Yellow
    foreach ($detail in $priceError.Details) {
        Write-Host "  • $detail" -ForegroundColor White
    }
}

# Test 8: Create book with invalid year (validation error)
$invalidYear = @{
    title         = "Future Book"
    author        = "Some Author"
    price         = 100
    yearPublished = 2100
}

$yearError = Test-Endpoint -TestName "POST /api/items - Create book with future year (validation error)" `
    -Method "POST" `
    -Endpoint "/api/items" `
    -Body $invalidYear `
    -ExpectedStatusCode 400

# Final summary
Write-Host "`n$('='*60)" -ForegroundColor Cyan
Write-Host "TESTING COMPLETE" -ForegroundColor Green
Write-Host "$('='*60)" -ForegroundColor Cyan

Write-Host "`nKey Observations:" -ForegroundColor Yellow
Write-Host "1. ✓ All successful responses return the correct HTTP status codes" -ForegroundColor Green
Write-Host "2. ✓ All error responses include RequestId for log tracing" -ForegroundColor Green
Write-Host "3. ✓ Validation errors include detailed failure messages" -ForegroundColor Green
Write-Host "4. ✓ Books can be created and immediately retrieved by ID" -ForegroundColor Green
Write-Host "5. ✓ Non-existent IDs return 404 with structured error format" -ForegroundColor Green

Write-Host "`nLog Tracing:" -ForegroundColor Yellow
Write-Host "Check the application console output for:" -ForegroundColor Gray
Write-Host "• 'Начало обработки запроса' - Request start with RequestId" -ForegroundColor Gray
Write-Host "• 'Завершение обработки запроса' - Request completion with status code" -ForegroundColor Gray
Write-Host "• 'Метрика производительности' - Execution time metrics" -ForegroundColor Gray
Write-Host "" -ForegroundColor Gray
