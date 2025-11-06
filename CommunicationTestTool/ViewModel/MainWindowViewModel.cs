using ReactiveUI;

namespace CommunicationTestTool.ViewModel;

public class MainWindowViewModel : ReactiveObject
{
    private bool _isDark = false;
    private bool _isMargin = false;
    private bool _isMove = true;
    private bool _isSlow = true;
    private bool _isFull = false;
    private bool _isStay = false;
    private bool _isMin = true;
    private bool _isMax = true;
    private bool _isDrag = false;
    private bool _isResize = true;

    public bool IsDark
    {
        get => this._isDark;
        set => this.RaiseAndSetIfChanged(ref this._isDark, value);
    }
    
    public bool IsMargin
    {
        get => this._isMargin;
        set => this.RaiseAndSetIfChanged(ref this._isMargin, value);
    }
    
    public bool IsMove
    {
        get => this._isMove;
        set
        {
            this.RaiseAndSetIfChanged(ref this._isMove, value);
            if (!value)
                IsSlow = false;
        }
    }

    public bool IsSlow
    {
        get => this._isSlow;
        set => this.RaiseAndSetIfChanged(ref this._isSlow, value);
    }

    public bool IsFull
    {
        get => this._isFull;
        set => this.RaiseAndSetIfChanged(ref this._isFull, value);
    }

    public bool IsStay
    {
        get => this._isStay;
        set => this.RaiseAndSetIfChanged(ref this._isStay, value);
    }

    public bool IsMin
    {
        get => this._isMin;
        set => this.RaiseAndSetIfChanged(ref this._isMin, value);
    }

    public bool IsMax
    {
        get => this._isMax;
        set => this.RaiseAndSetIfChanged(ref this._isMax, value);
    }

    public bool IsDrag
    {
        get => this._isDrag;
        set => this.RaiseAndSetIfChanged(ref this._isDrag, value);
    }

    public bool IsResize
    {
        get => this._isResize;
        set => this.RaiseAndSetIfChanged(ref this._isResize, value);
    }
}