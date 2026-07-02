# GCash Bank Simulator

Console fintech simulation modeling e-wallet registration, verification, transfers, fees, account tiers, and spending analytics.

## Overview

A menu-driven banking application inspired by mobile wallet workflows — useful for demonstrating business logic, validation, and user flow design without external payment APIs.

## Features

### Registration
- Multi-step form with back-navigation (Backspace to previous field)
- Name validation (letters, spaces, periods only)
- 11-digit mobile number starting with `09`
- Minimum ₱500 initial deposit
- 4-digit PIN
- Account tiers: **Basic** (₱10k daily limit) or **Premium** (₱50k daily limit)
- Optional immediate account verification

### Authenticated menu
| Option | Feature |
|--------|---------|
| Cash In | Up to ₱50,000 per transaction |
| Send Money | ₱15 fee, category tagging, daily limit enforcement |
| Balance | Current balance display |
| Transactions | Full history |
| Loyalty Points | Earn and redeem points |
| Analytics | Spending breakdown by category |
| Verify Account | PIN-gated verification for send-money access |

## Tech stack

- C# console application
- Custom `ReadInputWithBack` helper for field-level navigation
- In-memory user list with `User` domain model

## Run

1. Open the solution in Visual Studio
2. Press **F5**
3. Use menu options 1 (Register) or 2 (Login)

## Author

**Jhon Kenneth Aguilar** — Business Systems Developer
