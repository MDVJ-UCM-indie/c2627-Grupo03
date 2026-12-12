using UnityEngine;

public class FragmentSpawner : MonoBehaviour
{
    public CoreFragmentController myCoreController;
    public GameObject fragmentPrefab;
    public Transform[] tableEdges;
    
    private void InstantiateFragments()
    {
        foreach(HeroData hero in myCoreController.AvailableHeroes)
        {
            GameObject currentHero = Instantiate(fragmentPrefab);
            currentHero.name = hero.DisplayName;
            currentHero.transform.SetParent(transform, true);
            currentHero.GetComponent<SpriteRenderer>().sprite = hero.Sprite;
            Vector2 randomSpawnPosition = RandomPointOnTable();
            currentHero.transform.position = new Vector3(randomSpawnPosition.x, randomSpawnPosition.y, 0);
            currentHero.GetComponent<FragmentData>().SetMyHeroData(hero);
        }

        foreach(BeastData beast in myCoreController.AvailableBeasts)
        {
            GameObject currentbeast = Instantiate(fragmentPrefab);
            currentbeast.name = beast.DisplayName;
            currentbeast.transform.SetParent(transform, true);
            currentbeast.GetComponent<SpriteRenderer>().sprite = beast.Sprite;
            Vector2 randomSpawnPosition = RandomPointOnTable();
            currentbeast.transform.position = new Vector3(randomSpawnPosition.x, randomSpawnPosition.y, 0);
            currentbeast.GetComponent<FragmentData>().SetMyBeastData(beast);
        }
    }
    public Vector2 RandomPointOnTable()
    {
        float randomY = Random.Range(tableEdges[1].transform.position.y, tableEdges[0].transform.position.y);
        float randomX = Random.Range(tableEdges[2].transform.position.x, tableEdges[3].transform.position.x);

        return new Vector2(randomX, randomY);
    }

    void Start()
    {
        InstantiateFragments();
    }

}
