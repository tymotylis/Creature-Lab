using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.Xml;
using System.IO;
using System.Xml.Serialization;
using SharpNeat.Network;
using System.Security.Cryptography;
using System;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;

public enum DataType
{ WalkingBest, WalkingFactory, WalkingPopCompressed, JumpingBest, JumpingFactory, JumpingPopCompressed, WalkingStats, JumpingStats }

public static class GameSaveLoader
{
    public static GameSave CurrentSave { get { return currentSave; } }
    public static ShopData ShopData { get { return decryptedShop; } }
    public static bool BoughtPremium { get; set; }
    public static MoneyIndicator MoneyIndicator { get; set; }
    public static ServiceManager Manager { get; set; }
    public static Pinger Pinger { get; set; }


    private static GameSave currentSave;
    private static ShopData decryptedShop;

    public static float PremiumMultiplier { get {
            if (PlayerPrefs.GetInt("PreferDoubleMoney") == 1) return 2;
                else return 1; }}

    public const int MoneyInjectionAmount = 100;

    //globabl game save
    public static void LoadGameSave()
    {
        string path = Application.persistentDataPath + "/save.UwU";

        if (!File.Exists(path))
        {
            CommitGameSave();
        }
        else
        {
            var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
            using (Stream stream = File.Open(path, FileMode.Open))
            {
                currentSave = (GameSave)binaryFormatter.Deserialize(stream);
            }

            decryptedShop = DecryptShop(currentSave.EncryptedShop);
        }
    }

    public static void CommitGameSave()
    {
        string path = Application.persistentDataPath + "/save.UwU";

        if (currentSave == null)
        {
            currentSave = new GameSave();
            decryptedShop = new ShopData();
        }

        currentSave.EncryptedShop = EncrypyShop();
        decryptedShop = DecryptShop(currentSave.EncryptedShop);

        using (Stream stream = File.Open(path, FileMode.Create))
        {
            var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
            binaryFormatter.Serialize(stream, currentSave);
        }
    }

    //evolution data - it's really big, so it's seperate and not saved to the cloud
    public static void SaveEvoData(EvolutionData data, bool jumpingData, int slot)
    {
        string path = string.Format("{0}/{1}_EvolutionData_{2}.UwU", Application.persistentDataPath, jumpingData ? "Jumping" : "Walking", slot);

        if (data == null)
        {
            File.Delete(path);
            return;
        }

        using (Stream stream = File.Open(path, FileMode.Create))
        {
            var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
            binaryFormatter.Serialize(stream, data);
        }
    }

    public static EvolutionData LoadEvoData(bool jumpingData, int slot)
    {
        string path = string.Format("{0}/{1}_EvolutionData_{2}.UwU", Application.persistentDataPath, jumpingData ? "Jumping" : "Walking", slot);

        if (!File.Exists(path))
        {
            return new EvolutionData();
        }
        else
        {
            var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
            using (Stream stream = File.Open(path, FileMode.Open))
            {
                return (EvolutionData)binaryFormatter.Deserialize(stream);
            }
        }
    }

    //data manipulation functions
    public static System.Object BytesToObject(TextAsset bytes)
    {
        var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
        using (Stream stream = new MemoryStream(bytes.bytes))
        {
            return binaryFormatter.Deserialize(stream);
        }
    }

    static ShopData DecryptShop(byte[] bytes)
    {
        DESCryptoServiceProvider des = new DESCryptoServiceProvider();
        byte[] key = { 245, 170, 199, 182, 251, 99, 159, 207 };
        byte[] iv = { 84, 87, 84, 60, 249, 86, 3, 90 };

        using (var fs = new MemoryStream(bytes))
        {
            using (var cryptoStream = new CryptoStream(fs, des.CreateDecryptor(key, iv), CryptoStreamMode.Read))
            {
                var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                return (ShopData)binaryFormatter.Deserialize(cryptoStream);
            }
        }
    }

    private static byte[] EncrypyShop()
    {
        DESCryptoServiceProvider des = new DESCryptoServiceProvider();
        byte[] key = { 245, 170, 199, 182, 251, 99, 159, 207 };
        byte[] iv = { 84, 87, 84, 60, 249, 86, 3, 90 };

        using (var fs = new MemoryStream())
        {
            using (var cryptoStream = new CryptoStream(fs, des.CreateEncryptor(key, iv), CryptoStreamMode.Write))
            {
                var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                binaryFormatter.Serialize(cryptoStream, decryptedShop);
                cryptoStream.FlushFinalBlock();

                return fs.ToArray();
            }
        }
    }

    //global save related functions
    public static void GetMoney(int amount)
    {
        decryptedShop.Money += Mathf.FloorToInt(amount * (GameSaveLoader.BoughtPremium ? PremiumMultiplier : 1));
        CommitGameSave();
    }

    public static void GetSpecialOffer()
    {
        //Data.Money += premiumMoneyGift;
        //SaveDataToFile();
        //LoadDataFromFile();
    }

    public static void RandomAdShown()
    {
        decryptedShop.PrevRandomAd = DateTime.Now;
        CommitGameSave();
    }

    public static void InjectedMoney()
    {
        decryptedShop.PrevMoneyInjection = DateTime.Now;
        decryptedShop.Money += MoneyInjectionAmount * (int)(GameSaveLoader.BoughtPremium ? PremiumMultiplier : 1);
        CommitGameSave();
    }

    public static bool BuySomething(int amount, string name)
    {
        if (decryptedShop.Money < amount)
        {
            MoneyIndicator.RemindOfOffer();
            return false;
        }

        decryptedShop.Money -= amount;
        decryptedShop.BoughtShit.Add(name);

        CommitGameSave();
        return true;
    }

    public static bool FinishLevel(int ind, LevelBundle bundle, int price = 0, bool itsASkip = false)
    {
        if (GameSaveLoader.ShopData.CurrentBundle == 0 && GameSaveLoader.ShopData.FinishedLevels.Count == 0)
        {
            decryptedShop.Money += 100;
        }


        if (decryptedShop.Money >= price)
        {
            if (price < 0)
            {
                decryptedShop.Money -= (GameSaveLoader.BoughtPremium ? (int)PremiumMultiplier : 1) * price;
            }
            else
            {
                decryptedShop.Money -= price;
            }
        }
        else
        {
            MoneyIndicator.RemindOfOffer();
            return false;
        }

        if (itsASkip) decryptedShop.SkippedLevelCount++;

        if (!decryptedShop.FinishedLevels.Contains(ind))
        //finish the level if not finished already
        {
            decryptedShop.FinishedLevels.Add(ind);
            //if (!skipMoney) Data.Money += Mathf.FloorToInt(BundleData[Data.CurrentBundle].Levels[ind].MoneyReward * (Data.BoughtPremium ? premiumMultiplier : 1));
        }

        CommitGameSave();
        return true;
    }

    public static void WinBundle(LevelBundle bundle)
    {
        if (decryptedShop.FinishedLevels.Count == bundle.Levels.Length)
        //finish the bundle if all levels are completed
        {
            decryptedShop.Money += Mathf.FloorToInt(bundle.Reward * (GameSaveLoader.BoughtPremium ? PremiumMultiplier : 1));
            decryptedShop.CurrentBundle++;
            decryptedShop.FinishedLevels = new List<int>();
            decryptedShop.SkippedLevelCount = 0;

            CommitGameSave();
        }
    }
}
