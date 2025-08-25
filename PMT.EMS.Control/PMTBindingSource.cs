//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Windows.Forms;

//public class PMTBindingSource : BindingSource
//{
//    private Stack<object> _undoStack = new Stack<object>();
//    private bool _isUndoing = false;

//    public event EventHandler UndoCompleted;

//    public PMTBindingSource() : base() { }

//    public PMTBindingSource(IContainer container) : base(container) { }

//    public PMTBindingSource(object dataSource, string dataMember) : base(dataSource, dataMember) { }

//    // Lưu trạng thái hiện tại vào stack
//    public void SaveState()
//    {
//        if (Current != null && !_isUndoing)
//        {
//            _undoStack.Push(CloneCurrentItem());
//        }
//    }

//    // Khôi phục trạng thái trước đó
//    public void Undo()
//    {
//        if (_undoStack.Count == 0 || Current == null) return;

//        _isUndoing = true;
//        try
//        {
//            RestoreItem(Current, _undoStack.Pop());
//            OnUndoCompleted(EventArgs.Empty);
//        }
//        finally
//        {
//            _isUndoing = false;
//        }
//    }

//    // Sao chép object hiện tại (shallow copy)
//    private object CloneCurrentItem()
//    {
//        if (Current is ICloneable cloneable)
//            return cloneable.Clone();

//        // Fallback: Manual copy using reflection
//        var type = Current.GetType();
//        var clone = Activator.CreateInstance(type);
//        foreach (var prop in type.GetProperties())
//        {
//            if (prop.CanWrite && prop.CanRead)
//                prop.SetValue(clone, prop.GetValue(Current));
//        }
//        return clone;
//    }

//    // Khôi phục dữ liệu từ saved state
//    private void RestoreItem(object target, object savedState)
//    {
//        var type = target.GetType();
//        foreach (var prop in type.GetProperties())
//        {
//            if (prop.CanWrite && prop.CanRead)
//                prop.SetValue(target, prop.GetValue(savedState));
//        }
//    }

//    protected virtual void OnUndoCompleted(EventArgs e)
//    {
//        UndoCompleted?.Invoke(this, e);
//    }

//    // Override các phương thức để tự động lưu trạng thái
//    protected override void OnCurrentChanged(EventArgs e)
//    {
//        SaveState();
//        base.OnCurrentChanged(e);
//    }

//    protected override void OnListChanged(ListChangedEventArgs e)
//    {
//        if (e.ListChangedType == ListChangedType.ItemChanged)
//            SaveState();
//        base.OnListChanged(e);
//    }
//}