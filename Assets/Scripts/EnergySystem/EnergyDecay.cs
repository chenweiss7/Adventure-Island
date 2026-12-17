using System;
using System.Collections;
using UnityEngine;


public class EnergyDecay
{
    private readonly IEnergyModel model;
    private readonly float interval;
    private readonly Action onChanged;
    private readonly Action onDepleted;

    private Coroutine decayRoutine;

    public EnergyDecay(IEnergyModel model, float interval, Action onChanged, Action onDepleted)
    {
        this.model = model;
        this.interval = interval;
        this.onChanged = onChanged;
        this.onDepleted = onDepleted;
    }

    public void StartDecay(MonoBehaviour context)
    {
        Stop(context);
        decayRoutine = context.StartCoroutine(DecayLoop());
    }

    private IEnumerator DecayLoop()
    {
        while (model.CurrentEnergy > 0)
        {
            yield return new WaitForSeconds(interval);

            model.Decrease(1);

            onChanged?.Invoke();

            if (model.CurrentEnergy <= 0)
                break;
        }

        decayRoutine = null;
        onDepleted?.Invoke();
    }

    public void Stop(MonoBehaviour context)
    {
        if (decayRoutine != null)
        {
            context.StopCoroutine(decayRoutine);
            decayRoutine = null;
        }
    }
}
