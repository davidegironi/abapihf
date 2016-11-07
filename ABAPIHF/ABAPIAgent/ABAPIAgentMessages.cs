#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.API.HF
{
    public class ABAPIAgentMessages
    {
        public const string AlreadyLoggedIn = "Already logged in.";
        public const string NotLoggedIn = "Not logged in.";
        public const string NotFound = "404 Not Found.";
        public const string AuthInstanceError = "Error loading the external login class engine.";
        public const string LoginError = "Error performing login.";
        public const string LoginErrorUnknown = "Unknown error performing login.";
        public const string LogoutError = "Error performing logout.";
        public const string LogoutErrorToken = "Exception happened removing token.";
        public const string SignUpCannot = "Can not sign up.";
        public const string SignOutCannot = "Can not sign out.";
        public const string RestoreParameterCannot = "Can not restore this parameter.";
        public const string ChangeParameterCannot = "Can not change this parameter.";
        public const string SignUpErrorUnknown = "Unknown error signing up.";
        public const string SignOutErrorUnknown = "Unknown error signing out.";
        public const string RestoreParameterErrorUnknown = "Unknown error restoring a parameter.";
        public const string ChangeParameterErrorUnknown = "Unknown error changing a parameter.";
        public const string PermissionDenied = "Can not perform this operation.";
        public const string ParameterMissing = "One parameter missing or not correct.";
        public const string InvalidPermission = "Invalid permission.";
        public const string InvalidSetting = "Invalid setting.";
        public const string InvalidSettingOrErrorUpserting = "Invalid setting or error happens upserting this value.";
        public const string InvalidRepository = "Invalid repository.";
        public const string CanNotLoadEntity = "Can not load entity."; public const string ListErrorUnknown = "Unknown error getting items.";
        public const string ListErrorInvalidInput = "Invalid input.";
        public const string ListErrorInvalidExpression = "Invalid expression {0}.";
        public const string ListErrorInvalidOrder = "Invalid order {0}.";
        public const string FindErrorUnknown = "Unknown error finding item.";
        public const string FindErrorInvalidInput = "Invalid input.";
        public const string FindErrorInvalidKeys = "Invalid keys.";
        public const string AddErrorUnknown = "Unknown error adding the item.";
        public const string AddErrorInvalidInput = "Invalid input.";
        public const string AddErrorInvalidItem = "Invalid input item.";
        public const string UpdateErrorUnknown = "Unknown error updating the item.";
        public const string UpdateErrorInvalidInput = "Invalid input.";
        public const string UpdateErrorInvalidItem = "Invalid input item.";
        public const string UpdateErrorInvalidKeys = "Invalid keys.";
        public const string UpdateWarningConcurrency = "the underlying values for the current record were changed.";
        public const string RemoveErrorUnknown = "Unknown error removing the item.";
        public const string RemoveErrorInvalidInput = "Invalid input.";
        public const string RemoveErrorInvalidKeys = "Invalid keys.";
    }
}
