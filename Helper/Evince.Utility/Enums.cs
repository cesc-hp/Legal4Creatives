namespace Evince.Utility
{
    /// <summary>
    /// Record Status
    /// </summary>
    public enum Status
    {
        Active = 1,
        InActive = 2,
        Pending = 3,
        Deleted = 4,
        Cancelled = 5,
        Completed = 6
    }

    public enum ServiceProcess
    {
        Individual = 1,
        Agent = 2
    }

    public enum IsUserConfirmCorporationStatement { 
    Yes = 1,
    No = 0
    }


    public enum LLCManagementStructure
    {
        select = -1,
        OneManager = 1,
        MoreThanOneManager = 2,
        AllLLCMembers = 3
    }

    public enum FutureFileDateSelect
    {
        select = -1,
        Yes = 1,
        No = 0
    }

    public enum DateFillingSelection
    {
        select = -1,
        FutureDate = 1,
        CurrentDate = 2
    }

    public enum NatureOfWork
    {
        select = -1,
        LiteraryWork = 1,
        WorkForTheVisualArts = 2,
        SoundRecording = 3,
        WorkForThePerformingArts = 4,
        MotionPictureAudioVisualWork = 5
    }

    public enum WorkMadeForHire
    {
        select = -1,
        Yes = 1,
        No = 2
    }

    public enum RegistrationOfWork
    {
        select = -1,
        Yes = 1,
        No = 2
    }

    public enum WorkVersion
    {
        select = -1,
        Yes = 1,
        No = 2
    }

    public enum LLCIdentifiers
    {
        select = -1,
        LLC = 1,
        LdotLdotCdot = 2,
        LimitedLiabilityCo = 3,
        LimitedLiabilityCompany = 4,
        LtdLiabilityCompany = 5,
        LtdLiabilityCo = 6

    }


    /// <summary>
    /// Enum: Status
    /// </summary>
    public enum DataStatus : byte
    {
        Active = 1,
        Inactive = 2
    }

    public enum SubscriptionDataStatus : byte
    {
        Active = 1,
        Inactive = 2,
        Cancelled = 5
    }

    public enum IsDeleted
    {
        True = 1,
        False = 2
    }

    // enum for IsTermsAccepted
    public enum IsTermsAccepted
    {
        False = 0,
        True = 1
    }

    public enum IsPaidService
    {
        False = 0,
        True = 1
    }


    // User Profile Tab Enums
    public enum Tab
    {
        profile,
        mySubscription,
        myAlaCarteServices
    }

    public enum IsFormBasedService
    {
        False = 0,
        True = 1
    }

    public enum IsTemplateBasedService
    {
        False = 0,
        True = 1
    }

    public enum TradeMarkTypeEnum
    {
        select = -1,
        DesignMark = 1,
        PlainWordMark = 2,
        TradeDress = 3
    }

    public enum OwnerOfTradeMark {
        select = -1,
        IndividualSoleProprietor = 1,
        Partnership = 2,
        CorporationOrLLC = 3
    }

    public enum IsFedralApplication
    {
        select = -1,
        Yes = 1,
        No = 2
    }

    public enum IncludeColorAsMarkEnum
    {
        select = -1,
        Yes = 1,
        No = 2
    }

}
