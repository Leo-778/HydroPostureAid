using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HydroPostureAid.ViewModels
{
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void Raise([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        protected bool Set<T>(ref T field, T value, [CallerMemberName] string name = null)
        { if (Equals(field, value)) return false; field = value; Raise(name); return true; }
    }
}
