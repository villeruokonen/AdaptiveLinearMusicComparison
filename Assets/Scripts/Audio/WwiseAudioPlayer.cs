using System;
using UnityEngine;

namespace Game.Audio
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AkGameObj))]
    public class WwiseAudioPlayer : MonoBehaviour
    {
        public uint PlayingId => _playingId;

        [SerializeField] private AK.Wwise.Event _defaultEvent;

        private GameObject Object => _responsibleObject ? _responsibleObject : gameObject;

        [SerializeField] private GameObject _responsibleObject;

        private uint _playingId;

        private AkAudioListener _listener;

        private void Awake()
        {
            if (_responsibleObject)
                AkUnitySoundEngine.RegisterGameObj(_responsibleObject);
            else AkUnitySoundEngine.RegisterGameObj(gameObject);
        }

        private GameObject GetListenerObject()
        {
            if (_listener == null)
                _listener = FindFirstObjectByType<AkAudioListener>();

            if (_listener != null)
                return _listener.gameObject;

            return null;
        }

        public void Play()
        {
            PlayEvent(_defaultEvent);
        }

        public void PlayEvent(AK.Wwise.Event _event)
        {
            if (_event == null)
                return;

            if (_event.IsValid())
                _playingId = AkUnitySoundEngine.PostEvent(_event.Name, Object);
        }

        public void Stop()
        {
            if (_playingId != AkUnitySoundEngine.AK_INVALID_PLAYING_ID)
                AkUnitySoundEngine.StopPlayingID(_playingId);
        }
    }
}
