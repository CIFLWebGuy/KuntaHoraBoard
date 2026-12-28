using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Security.Principal;
using System.Text;

namespace KuntaHoraData
{
    /// <summary>
    /// Provides methods to access the card data.
    /// </summary>
    public static class CardData
    {
        private static OleDbConnection GetConnection()
        {
            return new OleDbConnection(Settings.Default.DBConn);
        }

        /// <summary>
        /// Gets the specified population card.
        /// </summary>
        /// <param name="population">The population.</param>
        /// <returns>The a <see cref="PopulationCard" /> object that contains specified card.</returns>
        public static PopulationCard GetPopulationCard(int population)
        {
            PopulationCard card = new PopulationCard();

            using(OleDbConnection connection = GetConnection())
            {
                using(OleDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT * FROM PopulationCards WHERE CardID = @population;";
                    command.CommandType = CommandType.Text;
                    
                    command.Parameters.AddWithValue("@population", population);

                    connection.Open();

                    using(OleDbDataReader reader = command.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            int col = (int)reader["ColumnNo"];

                            card.TotalPopulation = population;
                            card.Lumber[col].Value = (int)reader["Lumber"];
                            card.Lumber[col].Locked = (bool)reader["LumberLocked"];
                            card.Lumber[col].ForceBuilding = (bool)reader["LumberForced"];

                            card.Groceries[col].Value = (int)reader["Grocery"];
                            card.Groceries[col].Locked = (bool)reader["GroceryLocked"];
                            card.Groceries[col].ForceBuilding = (bool)reader["GroceryForced"];

                            card.Taverns[col].Value = (int)reader["Tavern"];
                            card.Taverns[col].Locked = (bool)reader["TavernLocked"];
                            card.Taverns[col].ForceBuilding = (bool)reader["TavernForced"];
                        }

                        reader.Close();
                        connection.Close();
                    }
                }
            }

            return card;
        }

        /// <summary>
        /// Saves the specified population card.
        /// </summary>
        /// <param name="card">The card to save.</param>
        /// <remarks>This method will update or insert rows as needed.</remarks>
        public static void SavePopulationCard(PopulationCard card)
        {
            for(int i = 0; i < 5; i++)
            {
                if(PopulationCardExists(card.TotalPopulation, i))
                {
                    UpdatePopulationCard(card.TotalPopulation, i, card.Lumber[i], card.Groceries[i], card.Taverns[i]);
                }
                else
                {
                    InsertPopulationCard(card.TotalPopulation, i, card.Lumber[i], card.Groceries[i], card.Taverns[i]);
                }
            }
        }

        private static bool PopulationCardExists(int population, int column)
        {
            bool gotIt;

            using (OleDbConnection conn = GetConnection())
            {
                using(OleDbCommand command = conn.CreateCommand())
                {
                    command.CommandText = "SELECT CardID, ColumnNo FROM PopulationCards WHERE CardID = @population AND ColumnNo = @column;";
                    command.CommandType = CommandType.Text;
                    
                    command.Parameters.AddWithValue("@population", population);
                    command.Parameters.AddWithValue("@column", column);

                    conn.Open();

                    using(OleDbDataReader reader = command.ExecuteReader())
                    {
                        gotIt =  reader.Read();
                        reader.Close();
                        conn.Close();
                    }
                }
            }

            return gotIt;
        }

        private static void UpdatePopulationCard(int population, int column, Commodity lumber, Commodity grocery, Commodity tavern)
        {
            using (OleDbConnection conn = GetConnection())
            {
                using (OleDbCommand command = conn.CreateCommand())
                {
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE PopulationCards");
                    sql.AppendLine("SET Lumber=@lumberValue, ");
                    sql.AppendLine("LumberLocked=@lumberLocked, ");
                    sql.AppendLine("LumberForced=@lumberForced, ");
                    sql.AppendLine("Grocery=@groceryValue, ");
                    sql.AppendLine("GroceryLocked=@groceryLocked, ");
                    sql.AppendLine("GroceryForced=@groceryForced, ");
                    sql.AppendLine("Tavern=@tavernValue, ");
                    sql.AppendLine("TavernLocked=@tavernLocked, ");
                    sql.AppendLine("TavernForced=@tavernForced");
                    sql.AppendLine("WHERE CardID=@population AND ColumnNo=@column;");

                    command.CommandText = sql.ToString();
                    command.CommandType= CommandType.Text;

                    command.Parameters.AddWithValue("@lumberValue", lumber.Value);
                    command.Parameters.AddWithValue("@lumberLocked", lumber.Locked);
                    command.Parameters.AddWithValue("@lumberForced", lumber.ForceBuilding);
                    command.Parameters.AddWithValue("@groceryValue", grocery.Value);
                    command.Parameters.AddWithValue("@groceryLocked", grocery.Locked);
                    command.Parameters.AddWithValue("@groceryForced", grocery.ForceBuilding);
                    command.Parameters.AddWithValue("@tavernValue", tavern.Value);
                    command.Parameters.AddWithValue("@tavernLocked", tavern.Locked);
                    command.Parameters.AddWithValue("@tavernForced", tavern.ForceBuilding);
                    command.Parameters.AddWithValue("@population", population);
                    command.Parameters.AddWithValue("@column", column);

                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }

        private static void InsertPopulationCard(int population, int column, Commodity lumber, Commodity grocery, Commodity tavern)
        {
            using (OleDbConnection conn = GetConnection())
            {
                using (OleDbCommand command = conn.CreateCommand())
                {
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("INSERT INTO PopulationCards (CardID, ColumnNo, Lumber, LumberLocked, LumberForced, Grocery, GroceryLocked, GroceryForced, Tavern, TavernLocked, TavernForced)");
                    sql.AppendLine("VALUES(@population, @column, @lumberValue, @lumberLocked, @lumberForced, @groceryValue, @groceryLocked, @groceryForced, @tavernValue, @tavernLocked, @tavernForced);");

                    command.CommandText = sql.ToString();
                    command.CommandType = CommandType.Text;

                    command.Parameters.AddWithValue("@population", population);
                    command.Parameters.AddWithValue("@column", column);
                    command.Parameters.AddWithValue("@lumberValue", lumber.Value);
                    command.Parameters.AddWithValue("@lumberLocked", lumber.Locked);
                    command.Parameters.AddWithValue("@lumberForced", lumber.ForceBuilding);
                    command.Parameters.AddWithValue("@groceryValue", grocery.Value);
                    command.Parameters.AddWithValue("@groceryLocked", grocery.Locked);
                    command.Parameters.AddWithValue("@groceryForced", grocery.ForceBuilding);
                    command.Parameters.AddWithValue("@tavernValue", tavern.Value);
                    command.Parameters.AddWithValue("@tavernLocked", tavern.Locked);
                    command.Parameters.AddWithValue("@tavernForced", tavern.ForceBuilding);

                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }

        /// <summary>
        /// Gets the specified production card.
        /// </summary>
        /// <param name="production">The total production.</param>
        /// <returns>The a <see cref="ProductionCard" /> object that contains specified card.</returns>
        public static ProductionCard GetProductionCard(int production)
        {
            ProductionCard card = new ProductionCard();

            using (OleDbConnection connection = GetConnection())
            {
                using (OleDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT * FROM ProductionCards WHERE CardID = @production;";
                    command.CommandType = CommandType.Text;

                    command.Parameters.AddWithValue("@production", production);

                    connection.Open();

                    using (OleDbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int col = (int)reader["ColumnNo"];

                            card.TotalProduction = production;
                            card.Ore[col].Value = (int)reader["Ore"];
                            card.Ore[col].Locked = (bool)reader["OreLocked"];
                            card.Ore[col].ForceBuilding = (bool)reader["OreForced"];

                            card.Silver[col].Value = (int)reader["Silver"];
                            card.Silver[col].Locked = (bool)reader["SilverLocked"];
                            card.Silver[col].ForceBuilding = (bool)reader["SilverForced"];

                            card.Permits[col].Value = (int)reader["Permits"];
                            card.Permits[col].Locked = (bool)reader["PermitsLocked"];
                            card.Permits[col].ForceBuilding = (bool)reader["PermitsForced"];
                        }

                        reader.Close();
                        connection.Close();
                    }
                }
            }

            return card;
        }

        /// <summary>
        /// Saves the specified production card.
        /// </summary>
        /// <param name="card">The card to save.</param>
        /// <remarks>This method will update or insert rows as needed.</remarks>
        public static void SaveProductionCard(ProductionCard card)
        {
            for (int i = 0; i < 5; i++)
            {
                if (ProductionCardExists(card.TotalProduction, i))
                {
                    UpdateProductionCard(card.TotalProduction, i, card.Ore[i], card.Silver[i], card.Permits[i]);
                }
                else
                {
                    InsertProductionCard(card.TotalProduction, i, card.Ore[i], card.Silver[i], card.Permits[i]);
                }
            }
        }

        private static bool ProductionCardExists(int Production, int column)
        {
            bool gotIt;

            using (OleDbConnection conn = GetConnection())
            {
                using (OleDbCommand command = conn.CreateCommand())
                {
                    command.CommandText = "SELECT CardID, ColumnNo FROM ProductionCards WHERE CardID = @Production AND ColumnNo = @column;";
                    command.CommandType = CommandType.Text;

                    command.Parameters.AddWithValue("@pProduction", Production);
                    command.Parameters.AddWithValue("@column", column);

                    conn.Open();

                    using (OleDbDataReader reader = command.ExecuteReader())
                    {
                        gotIt = reader.Read();
                        reader.Close();
                        conn.Close();
                    }
                }
            }

            return gotIt;
        }

        private static void UpdateProductionCard(int production, int column, Commodity ore, Commodity silver, Commodity permits)
        {
            using (OleDbConnection conn = GetConnection())
            {
                using (OleDbCommand command = conn.CreateCommand())
                {
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE ProductionCards");
                    sql.AppendLine("SET Ore=@oreValue, ");
                    sql.AppendLine("OreLocked=@oreLocked, ");
                    sql.AppendLine("OreForced=@oreForced, ");
                    sql.AppendLine("Silver=@silverValue, ");
                    sql.AppendLine("SilverLocked=@silverLocked, ");
                    sql.AppendLine("SilverForced=@silverForced, ");
                    sql.AppendLine("permits=@permitsValue, ");
                    sql.AppendLine("permitsLocked=@permitsLocked, ");
                    sql.AppendLine("permitsForced=@permitsForced");
                    sql.AppendLine("WHERE CardID=@production AND ColumnNo=@column;");

                    command.CommandText = sql.ToString();
                    command.CommandType = CommandType.Text;

                    command.Parameters.AddWithValue("@oreValue", ore.Value);
                    command.Parameters.AddWithValue("@oreLocked", ore.Locked);
                    command.Parameters.AddWithValue("@oreForced", ore.ForceBuilding);
                    command.Parameters.AddWithValue("@silverValue", silver.Value);
                    command.Parameters.AddWithValue("@silverLocked", silver.Locked);
                    command.Parameters.AddWithValue("@silverForced", silver.ForceBuilding);
                    command.Parameters.AddWithValue("@permitsValue", permits.Value);
                    command.Parameters.AddWithValue("@permitsLocked", permits.Locked);
                    command.Parameters.AddWithValue("@permitsForced", permits.ForceBuilding);
                    command.Parameters.AddWithValue("@production", production);
                    command.Parameters.AddWithValue("@column", column);

                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }

        private static void InsertProductionCard(int production, int column, Commodity ore, Commodity silver, Commodity permits)
        {
            using (OleDbConnection conn = GetConnection())
            {
                using (OleDbCommand command = conn.CreateCommand())
                {
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("INSERT INTO ProductionCards (CardID, ColumnNo, Ore, OreLocked, OreForced, Silver, SilverLocked, SilverForced, Permits, PermitsLocked, PermitsForced)");
                    sql.AppendLine("VALUES(@production, @column, @oreValue, @oreLocked, @oreForced, @silverValue, @silverLocked, @silverForced, @permitsValue, @permitsLocked, @permitsForced);");

                    command.CommandText = sql.ToString();
                    command.CommandType = CommandType.Text;

                    command.Parameters.AddWithValue("@production", production);
                    command.Parameters.AddWithValue("@column", column);
                    command.Parameters.AddWithValue("@oreValue", ore.Value);
                    command.Parameters.AddWithValue("@oreLocked", ore.Locked);
                    command.Parameters.AddWithValue("@oreForced", ore.ForceBuilding);
                    command.Parameters.AddWithValue("@silverValue", silver.Value);
                    command.Parameters.AddWithValue("@silverLocked", silver.Locked);
                    command.Parameters.AddWithValue("@silverForced", silver.ForceBuilding);
                    command.Parameters.AddWithValue("@permitsValue", permits.Value);
                    command.Parameters.AddWithValue("@permitsLocked", permits.Locked);
                    command.Parameters.AddWithValue("@permitsForced", permits.ForceBuilding);

                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }
    }
}
