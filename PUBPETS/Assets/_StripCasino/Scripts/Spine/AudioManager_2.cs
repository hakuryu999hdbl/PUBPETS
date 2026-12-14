using System.Collections;
using System.Collections.Generic;
using UnityEngine;


    public class AudioManager_2 : MonoBehaviour
    {
        public static AudioManager_2 _Instance;

        public AudioClip[] audioClip;

        public AudioSource AudioSource;

        void Start()
        {
            _Instance = this;

           
        }


        private const double UiSelectCooldownSeconds = 0.1;
        private double nextUiSelectTime = double.NegativeInfinity;

        public static void PlayUiSelect()
        {
            if (_Instance == null) return;

            double now = Time.unscaledTimeAsDouble;
            if (now < _Instance.nextUiSelectTime) return;

            _Instance.nextUiSelectTime = now + UiSelectCooldownSeconds;
            SoundPlay(1);
        }

        public static void SoundPlay(int iType)
        {

            AudioSource aS = _Instance.GetComponent<AudioSource>();
            aS.PlayOneShot(_Instance.audioClip[iType]);
        }
    }
