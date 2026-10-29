using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class MoedaTests
{
    [UnityTest]
    public IEnumerator MoedaGiraSozinha()
    {
        Time.timeScale = 1f;
        // 1. Preparar: cria uma moeda na cena de teste
        var moeda = new GameObject("Moeda").AddComponent<Moeda>();
        Quaternion rotacaoInicial = moeda.transform.rotation;

        // 2. Agir: deixa o jogo rodar por meio segundo
        yield return new WaitForSeconds(0.5f);

        // 3. Verificar: a rotação tem que ter mudado
        Assert.AreNotEqual(rotacaoInicial, moeda.transform.rotation);

        Object.Destroy(moeda.gameObject);
    }
}