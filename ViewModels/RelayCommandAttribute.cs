
namespace HMI_kuka.ViewModels
{
    internal class RelayCommandAttribute : Attribute
    {
        public string CanExecute { get; set; }
    }
}