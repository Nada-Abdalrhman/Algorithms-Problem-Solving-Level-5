namespace MyString;
using System.Collections.Generic;
public class ClsMyString
{
    private Stack<string> _Undo = new Stack<string>();
    private Stack<string> _Redo = new Stack<string>();
    private string _Value = "";
    public string Value
    {
        get
        {
            return _Value;
        }
        set
        {
            _Undo.Push(_Value);
            _Value = value;
        }
    }
    public void Undo()
    {
        if(_Undo.Count > 0)
        {
            _Redo.Push(_Value);
            _Value = _Undo.Peek();
            _Undo.Pop();
        }
    }
    public void Redo()
    {
        if(_Redo.Count > 0)
        {
            _Undo.Push(_Value);
            _Value = _Redo.Peek();
            _Redo.Pop();
        }
    }
}