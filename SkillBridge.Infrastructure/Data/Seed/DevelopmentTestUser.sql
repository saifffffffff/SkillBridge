-- Local development only. Adds one active user so login can be tried before registration exists.
-- The password is in SkillBridge.Api/SkillBridge.Api.http. Delete this user before any real deployment.
IF NOT EXISTS (SELECT 1 FROM users WHERE Email = N'coordinator@skillbridge.test')
    INSERT INTO users (FullName, Email, PasswordHash, Role, Status)
    VALUES (N'Test Coordinator', N'coordinator@skillbridge.test', N'AQAAAAIAAYagAAAAENiRrX/J049mfnnC1jzdO2UJjNv64+LPTnMbEwkS33iINgUp+eEFPJJbF+ZjbE5E4g==', N'Coordinator', N'Active');