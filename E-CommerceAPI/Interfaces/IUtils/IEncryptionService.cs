
namespace E_CommerceAPI.Interfaces.IUtils
{
    public interface IEncryptionService
    {
        string EncryptPassword(string password);

        bool VerifyPassword(string password, string hash);
    }
}