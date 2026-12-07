using System;

namespace GameClientApp.Data.Users;

public readonly record struct UserCredentials(Guid userID,string Username, string Password);