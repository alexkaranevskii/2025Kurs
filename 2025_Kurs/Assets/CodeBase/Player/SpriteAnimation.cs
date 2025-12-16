using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(SpriteRenderer))]

public class SpriteAnimation : MonoBehaviour
{
    // частота смены кадров
    [SerializeField] [Range(1,30)] private int _frameRate =10; 
    // будет вызываться по окончанию анимации, если анимация не зациклена
    [SerializeField] private UnityEvent<string> _onComplete;
    [SerializeField] private AnimationClip[] _clips;

    // ссылка на компонент SpriteRenderer
    private SpriteRenderer _renderer;

    // сколько раз в секунду мы будем сменять анимацию
    // в зависимости от frameRate
    private float _secondPerFrame;

    // время, через которое нам нужно обновить наш спрайт
    private float _nextFrameTime;

    // текущий спрайт
    private int _currentFrame;

    //  анимация проигрывается - да, нет
    private bool _isPlaying = true;

    private int _currentClip;

    private void Start()
    {
        // инициализация компонента SpriteRenderer
        _renderer = GetComponent<SpriteRenderer>();
        _secondPerFrame = 1f / _frameRate;
  
        StartAnimation();
    }

    private void OnBecameVisible()
    {
        enabled = _isPlaying;
    }

    private void OnBecameInvisible()
    {
        enabled = false;
    }

    public void SetClip(string clipName)
    {
        for (var i=0; i< _clips.Length; i++)
        {
            if (_clips[i].Name == clipName)
            {
                _currentClip = i;
                StartAnimation();
                return;
            }
        }
        enabled = _isPlaying = false;
    }

    private void StartAnimation()
    {
        _nextFrameTime = Time.time + _secondPerFrame;
         enabled = _isPlaying = true;
        _currentFrame = 0;
    }

    private void OnEnable()
    {
        _nextFrameTime += Time.time + _secondPerFrame;
    }


    private void Update()
    {
        if (_nextFrameTime > Time.time) return;

        var clip = _clips[_currentClip];

        if(_currentFrame >= clip.Sprites.Length)
        {
            if (clip.Loop)
            {
                _currentFrame = 0;
            }
            else
            {
                enabled = _isPlaying = clip.AllowNextClip;
                clip.OnComplete?.Invoke();
                _onComplete?.Invoke(clip.Name);
               
                if(clip.AllowNextClip)
                {
                    _currentFrame = 0;
                    _currentClip = (int)Mathf.Repeat(_currentClip + 1, _clips.Length);
                }
            }
            return;

        }

        _renderer.sprite = clip.Sprites[_currentFrame];
        _nextFrameTime += _secondPerFrame;
        _currentFrame++;
    }
}

[Serializable]
public class AnimationClip { 

    [SerializeField] private string _name;
    [SerializeField] private Sprite[] _sprites;
    [SerializeField] private bool _loop;
    [SerializeField] private bool _allowNextClip;
    [SerializeField] private UnityEvent _onComplete;

    public string Name => _name;

    public Sprite[] Sprites  => _sprites;

    public bool Loop => _loop;
    public bool AllowNextClip  => _allowNextClip;
    public UnityEvent OnComplete => _onComplete;
}




