namespace KomunaliniuP.Common
{
    public static class ErrorMessages
    {
        public static string Get(ErrorCode code) => code switch
        {
            ErrorCode.UserNotFound => "Tokio vartotojo nėra.",
            ErrorCode.InvalidPassword => "Neteisingas slaptažodis.",
            ErrorCode.ValidationError => "Neteisingi įvesti duomenys.",
            ErrorCode.DatabaseError => "Duomenų bazės klaida. Bandykite vėliau.",
            ErrorCode.AccessDenied => "Neturite teisių atlikti šį veiksmą.",
            _ => "Įvyko netikėta klaida."
        };
    }
}
