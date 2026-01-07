using KomunaliniuP.UI;

namespace KomunaliniuP.Common
{
    public static class FormRunner
    {
        public static void Run(Action action)
        {
            try
            {
                action();
            }
            catch (AppException ex)
            {
                UiAlerts.Error(ErrorMessages.Get(ex.Code));
            }
            catch (ArgumentException ex)
            {
                UiAlerts.Error(ex.Message);
            }
            catch
            {
                UiAlerts.Error(ErrorMessages.Get(ErrorCode.Unknown));
            }
        }
    }
}
