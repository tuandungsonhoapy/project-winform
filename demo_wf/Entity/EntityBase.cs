//using System.ComponentModel;

//namespace demo_wf.Entity
//{
//    public enum ObjectState
//    {
//        Unchanged,
//        Added,
//        Modified,
//        Deleted
//    }

//    public abstract class EntityBase : INotifyPropertyChanged
//    {
//        private ObjectState _state = ObjectState.Unchanged;

//        public ObjectState State
//        {
//            get => _state;
//            set
//            {
//                _state = value;
//                OnPropertyChanged(nameof(State));
//            }
//        }

//        public event PropertyChangedEventHandler PropertyChanged;

//        protected virtual void OnPropertyChanged(string propertyName)
//        {
//            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
//        }

//        // Ví dụ: Khi set property bất kỳ, tự động set State = Modified nếu không phải Added/Deleted
//        protected void SetProperty<T>(ref T field, T value, string propertyName)
//        {
//            if (!Equals(field, value))
//            {
//                field = value;
//                OnPropertyChanged(propertyName);
//                if (State != ObjectState.Added && State != ObjectState.Deleted)
//                {
//                    State = ObjectState.Modified;
//                }
//            }
//        }
//    }
//}
