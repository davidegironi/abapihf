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
        public const string RefrehLoginTokenError = "Error performing login token refresh.";
        public const string RefrehLoginTokenIsDisabled = "The login token refresh is disabled.";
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
        public const string PermissionsIsDisabled = "Permissions are disabled.";
        public const string SettingsIsDisabled = "Settings are disabled.";
        public const string ConcurrencyHelperIsDisabled = "Concurrency helper is disabled.";
        public const string InvalidPermission = "Invalid permission.";
        public const string InvalidSetting = "Invalid setting.";
        public const string InvalidSettingOrErrorUpserting = "Invalid setting or error happens upserting this value.";
        public const string InvalidRepository = "Invalid repository.";
        public const string InvalidInputBody = "Invalid input body.";
        public const string CanNotLoadEntity = "Can not load entity.";
        public const string ConcurrencyStatusUnknown = "Unknown concurrency status.";
        public const string ConcurrencyStatusErrorUpdate = "Error updating concurrency status.";
        public const string ListErrorUnknown = "Unknown error getting items.";
        public const string ListErrorInvalidInput = "Invalid input.";
        public const string ListErrorInvalidExpression = "Invalid expression {0}.";
        public const string ListErrorInvalidOrder = "Invalid order selector.";
        public const string FindErrorUnknown = "Unknown error finding item.";
        public const string FindErrorInvalidInput = "Invalid input.";
        public const string FindErrorInvalidKeys = "Invalid keys.";
        public const string CanAddErrorUnknown = "Unknown error adding the item.";
        public const string CanAddErrorInvalidInput = "Invalid input.";
        public const string CanAddErrorInvalidItem = "Invalid input item.";
        public const string CanUpdateErrorUnknown = "Unknown error updating the item.";
        public const string CanUpdateErrorInvalidInput = "Invalid input.";
        public const string CanUpdateErrorInvalidItem = "Invalid input item.";
        public const string CanUpdateErrorInvalidKeys = "Invalid keys.";
        public const string CanRemoveErrorUnknown = "Unknown error removing the item.";
        public const string CanRemoveErrorInvalidInput = "Invalid input.";
        public const string CanRemoveErrorInvalidKeys = "Invalid keys.";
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
        public const string GetLogsErrorInvalidInput = "Invalid input.";
        public const string GetLogsErrorInvalidKeys = "Invalid keys.";
        public const string GetLogsErrorUnknown = "Unknown error getting logs.";
    }
}
