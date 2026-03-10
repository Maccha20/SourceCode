[System.Serializable]
public class PlayerData
{
    public int level = 1;
    public int HP = 30;
    public int MP = 8;
    public int exp = 0;

    public string P_buki = "なし";
    public string P_bougu = "なし";

    public float pos_x = 0;
    public float pos_z = -24;

    public string placeN = "始まりの森";
    public string SceneN = "SampleScene";

    public bool girl = false;
    public bool girl_fight = true;

    public int G_level = 1;
    public int G_HP = 25;
    public int G_MP = 10;
    public int G_exp = 0;
    public string G_buki = "なし";
    public string G_bougu = "なし";

    public int money = 50;

    // コピーコンストラクタ
    public PlayerData(PlayerData other)
    {
        level = other.level;
        HP = other.HP;
        MP = other.MP;
        exp = other.exp;
        P_buki = other.P_buki;
        P_bougu = other.P_bougu;
        pos_x = other.pos_x;
        pos_z = other.pos_z;
        placeN = other.placeN;
        SceneN = other.SceneN;
        money = other.money;
        girl = other.girl;
        girl_fight = other.girl_fight;
        G_level = other.G_level;
        G_HP = other.G_HP;
        G_MP = other.G_MP;
        G_exp = other.G_exp;
        G_buki = other.G_buki;
        G_bougu = other.G_bougu;
    }

    public PlayerData() { } 
}
