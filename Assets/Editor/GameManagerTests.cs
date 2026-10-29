using UnityEngine;
using NUnit.Framework;

public class GameManagerTests
{
    GameManager gameManager;
    GameObject porta;

    [SetUp]
    public void Preparar()
    {
        gameManager = new GameObject("GameManager").AddComponent<GameManager>();
        porta = new GameObject("Porta");
        gameManager.porta = porta;
        //Time.timeScale = 1f;
    }

    [TearDown]
    public void Limpar()
    {
        Object.DestroyImmediate(gameManager.gameObject);
        Object.DestroyImmediate(porta);
        //Time.timeScale = 1f;
    }

    // Bug 8
    [Test]
    public void PortaAbreQuandoAtingeMeta()
    {
        gameManager.meta = 1;
        gameManager.AdicionarPonto();
        Assert.IsFalse(porta.activeSelf, "Com 1/1 ponto, a porta deveria abrir");
    }

    [Test]
    public void PortaContinuaFechadaAntesDaMeta()
    {
        gameManager.meta = 2;
        gameManager.AdicionarPonto();
        Assert.IsTrue(porta.activeSelf);
    }

    // Bug 7
    [Test]
    public void PrimeiroDanoNaoDaGameOver()
    {
        gameManager.vida = 3;
        gameManager.PerderVida();
        Assert.AreEqual(2, gameManager.vida);
        Assert.AreEqual(1f, Time.timeScale, "Com 2 vidas, o jogo não deveria acabar");
    }

    [Test]
    public void UltimaVidaDaGameOver()
    {
        gameManager.vida = 1;
        gameManager.PerderVida();
        Assert.AreEqual(0f, Time.timeScale);
    }
}
