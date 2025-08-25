using System.ComponentModel;

namespace PMT.EMS.Entity
{
    public enum ObjectState
    {
        Unchanged,
        Added,
        Modified,
        Deleted
    }

    public abstract class EntityBase : INotifyPropertyChanged
    {
        private ObjectState _state = ObjectState.Unchanged;

        public ObjectState State
        {
            get => _state;
            set
            {
                _state = value;
                OnPropertyChanged(nameof(State));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Ví dụ: Khi set property bất kỳ, tự động set State = Modified nếu không phải Added/Deleted
        protected void SetProperty<T>(ref T field, T value, string propertyName)
        {
            if (!Equals(field, value))
            {
                field = value;
                OnPropertyChanged(propertyName);
                if (State != ObjectState.Added && State != ObjectState.Deleted)
                {
                    State = ObjectState.Modified;
                }
            }
        }

        public virtual EntityBase Clone()
        {
            // Dùng MemberwiseClone để sao chép shallow, override trong class con nếu cần deep clone
            return (EntityBase)MemberwiseClone();
        }

        public virtual bool ContentEquals(EntityBase other)
        {
            if (other == null) return false;

            foreach (var prop in GetType().GetProperties())
            {
                if (prop.Name == nameof(State)) continue;

                var val1 = prop.GetValue(this);
                var val2 = prop.GetValue(other);

                if (!Equals(val1, val2)) return false;
            }

            return true;
        }
    }
}
