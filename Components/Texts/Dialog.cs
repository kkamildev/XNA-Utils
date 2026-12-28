

using Microsoft.Xna.Framework;
using XnaUtils.Animations;
using XnaUtils.Components.UI;

namespace XnaUtils.Components.Texts;

public class Dialog<T> : UIBase, IDisposable where T : struct, Enum
{

    public enum FadeOutOption
    {
        NOTHING,
        ALPHA,
        INSTANT
    }

    public class DialogPart
    {
        public string[] TranslationKeys{get;set;}
        public object[][] StringParams{get;set;} = [];
        public Color[] Colors{get;set;} = [];
        public float[] DurationTimes{get;set;}
        public float InTime{get;set;} = 0f;
        public float BetweenTime{get;set;} = 0.1f;
        public bool AutoNext{get;set;}
        public FadeOutOption FadeOut{get;set;} = FadeOutOption.NOTHING;
        public float OutTime{get;set;} = 0.1f;
    }

    private readonly DialogPart[] _parts;
    private readonly ShowingTextWrapper<T>[] _labels;
    private AnimationGroup _dialogAnimationGroup;
    private int _indexOfPart, _indexOfLabel;

    public event Action OnFinished;
    public event Action<int> OnNextPart;
    public event Action<int> OnPartFinished;
    public event Action OnTyping;

    public Dialog(ShowingTextWrapper<T>[] dialogLabels, DialogPart[] partsOfDialog)
    {
        _labels = dialogLabels;
        _parts = partsOfDialog;
        foreach (ShowingTextWrapper<T> label in _labels)
        {
            label.OnNewLetter += OnTyping;
        }
    }

    public void Start(int indexOfPart = 0)
    {
        NextPart(indexOfPart);
    }

    public void NextPart(int index)
    {
        if(index >= _parts.Length)
        {
            ResetLabelsFromPart();
            OnFinished?.Invoke();
            return;
        }
        OnNextPart?.Invoke(index);
        _indexOfPart = index;
        _indexOfLabel = 0;
        DialogPart part = _parts[_indexOfPart];
        ResetLabelsFromPart();

        for(int i = 0;i<_labels.Length;i++)
        {
            _labels[i].Text.TranslationKey = part.TranslationKeys[i];
            if(i < part.Colors.Length) _labels[i].Text.Color = part.Colors[i];
            if(i < part.StringParams.Length) _labels[i].Text.StringParams = part.StringParams[i];
        }

        foreach (ShowingTextWrapper<T> label in _labels)
        {
            label.UpdateTextData();
        }

        List<LinearAnimation> animations = [];
        animations.Add(new LinearAnimation(part.InTime + 0.001f, null, 0f, 1f));
        for(int i = 0;i<part.TranslationKeys.Length;i++)
        {
            animations.Add(new LinearAnimation(part.DurationTimes[i], null, 0f, 1f));
            animations.Add(new LinearAnimation(part.BetweenTime, NextLabel, 1f, 1f));
        }
        animations.Add(new LinearAnimation(part.OutTime, NextPartAuto, 1f, 0f));
        _dialogAnimationGroup = new([.. animations]);
    }

    private void NextPartAuto()
    {
        OnPartFinished?.Invoke(_indexOfPart);
        if (_parts[_indexOfPart].AutoNext)
        {
            NextPart();
        }
    }
    public void NextPart()
    {
        NextPart(_indexOfPart + 1);
    }

    private void NextLabel()
    {
        if(_indexOfLabel < _labels.Length - 1)
        {
            _indexOfLabel++;
        }
    }

    private void ResetLabelsFromPart()
    {
        foreach (ShowingTextWrapper<T> label in _labels)
        {
            label.Progress = 0f;
            label.Text.Alpha = 1f;
        }
    }


    public override void Update()
    {
        if(_dialogAnimationGroup != null)
        {
            _dialogAnimationGroup.Update();
            if(_dialogAnimationGroup.Animations.Length - 1 != _dialogAnimationGroup.Index && _dialogAnimationGroup.Index != 0)
            {
                _labels[_indexOfLabel].Progress = _dialogAnimationGroup.CurrentAnimation.Progress;
            }
            if(_dialogAnimationGroup.Animations.Length - 1 == _dialogAnimationGroup.Index)
            {
                switch(_parts[_indexOfPart].FadeOut)
                {
                    case FadeOutOption.ALPHA:
                        foreach (ShowingTextWrapper<T> label in _labels)
                        {
                            label.Text.Alpha = _dialogAnimationGroup.CurrentAnimation.Progress;
                        }
                    break;
                    case FadeOutOption.INSTANT:
                        if(_dialogAnimationGroup.CurrentAnimation.Progress <= 0)
                        {
                            foreach (ShowingTextWrapper<T> label in _labels)
                            {
                                label.Text.Alpha = 0f;
                            }
                        }
                    break;
                }
            }
        }
    }

    public override void Draw()
    {
        foreach (ShowingTextWrapper<T> label in _labels)
        {
            label.Draw();
        }
    }

    public void Dispose()
    {
        foreach (ShowingTextWrapper<T> label in _labels)
        {
            label.Dispose();
        }
    }

    public override Point MainPosition {
        get => base.MainPosition;
        set
        {
            Point differ = CalculatePositionDiffer(value);
            foreach (ShowingTextWrapper<T> label in _labels)
            {
                label.MainPosition += differ;
            }
            base.MainPosition = value;
        }
    }
}