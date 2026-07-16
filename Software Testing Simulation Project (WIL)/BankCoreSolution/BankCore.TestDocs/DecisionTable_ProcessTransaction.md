# Decision Table: ProcessTransaction(account, amount, transactionType, dailyLimitUsed)

This document enumerates the 3 boolean rules that affect ProcessTransaction and the expected outcome for each of the 8 combinations.

Rules (interpreted from code):
- R1: Account is active (true = active)
- R2: Sufficient funds (true = has funds)
- R3: Daily limit not exceeded (true = within limit)

Outcome: Approve only if all three are true; otherwise reject. (This mirrors the conservative behaviour expected for financial transactions.)

Table (A=active, F=funds, L=limit):

1. A=true, F=true, L=true => Approve
2. A=true, F=true, L=false => Reject
3. A=true, F=false, L=true => Reject
4. A=true, F=false, L=false => Reject
5. A=false, F=true, L=true => Reject
6. A=false, F=true, L=false => Reject
7. A=false, F=false, L=true => Reject
8. A=false, F=false, L=false => Reject

Notes: The decision on combination 2 (funds ok but limit exceeded) assumes the daily limit is applied after balance checks and will reject.
