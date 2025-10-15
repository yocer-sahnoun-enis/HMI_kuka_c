using System.Windows.Controls;

namespace HMI_kuka.Contracts.Services;

public interface IPageService
{
    Type GetPageType(string key);

    Page GetPage(string key);
}
