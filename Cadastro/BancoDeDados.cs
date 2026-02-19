using MySql.Data.MySqlClient;

namespace Cadastro_de_Pacientes
{
    public static class BancoDeDados
    {
        const string connectionString = "Server=localhost;Database=uc12;Uid=root;";//Caminho + Autenticação do nosso banco de dados

        public static bool InserirPaciente(Paciente paciente)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString)) //Criando uma instância de conexão
            {
                MySqlTransaction transaction = null;
                try
                {
                    connection.Open(); //Nesse momento eu estou batendo na porta do meu banco e abrindo uma conexão

                    transaction = connection.BeginTransaction();
                    // 1. INSERT MedicalInfo
                    string sqlMedical = @"
                                            INSERT INTO MedicalInfo
                                            (TipoSanguineo, Alergias, Altura, Peso )
                                            VALUES
                                            (@TipoSanguineo, @Alergia, @Altura, @Peso);
                                            SELECT LAST_INSERT_ID();";

                    int medicalInfoId;

                    using (MySqlCommand cmdMedical = new MySqlCommand(sqlMedical, connection, transaction))
                    {
                        cmdMedical.Parameters.AddWithValue("@TipoSanguineo", paciente.InformacoesMedicas.TipoSanguineo);
                        cmdMedical.Parameters.AddWithValue("@Alergia", paciente.InformacoesMedicas.Alergia);
                        cmdMedical.Parameters.AddWithValue("@Altura", paciente.InformacoesMedicas.Altura);
                        cmdMedical.Parameters.AddWithValue("@Peso", paciente.InformacoesMedicas.Peso);

                        medicalInfoId = Convert.ToInt32(cmdMedical.ExecuteScalar());
                    }

                    // 2. INSERT Paciente
                    string sqlPaciente = @"
                                    INSERT INTO Paciente
                                    (Nome, Idade, DataNascimento, Genero,  MedicalInfoId)
                                    VALUES
                                    (@Nome, @Idade, @DataNascimento, @Genero,  @MedicalInfoId);";

                    using (MySqlCommand cmdPaciente = new MySqlCommand(sqlPaciente, connection, transaction))
                    {
                        cmdPaciente.Parameters.AddWithValue("@Nome", paciente.Nome);
                        cmdPaciente.Parameters.AddWithValue("@Idade", paciente.Idade);
                        cmdPaciente.Parameters.AddWithValue("@DataNascimento", paciente.DataNascimento);
                        cmdPaciente.Parameters.AddWithValue("@Genero", paciente.Genero);
                        cmdPaciente.Parameters.AddWithValue("@MedicalInfoId", medicalInfoId);

                        cmdPaciente.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao conectar no banco de dados", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (transaction != null)
                        transaction.Rollback();
                    return false;
                }
            }
        }

        public static List<Paciente> BuscaPacientes()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString)) //Criando uma instância de conexão
            {
                try
                {
                    List<Paciente> pacientes = new List<Paciente>();
                    connection.Open(); //Nesse momento eu estou batendo na porta do meu banco e abrindo uma conexão

                    // 1. INSERT MedicalInfo
                    string sqlMedical = @"select m.*, p.* from paciente p inner join MedicalInfo m on m.Id = p.MedicalInfoId;";

                    using (MySqlCommand cmdMedical = new MySqlCommand(sqlMedical, connection))
                    {

                        MySqlDataReader resultado = cmdMedical.ExecuteReader();

                        while (resultado.Read())
                        {
                            Paciente paciente = new Paciente();
                            paciente.InformacoesMedicas.Id = Convert.ToInt32(resultado[0]);
                            paciente.InformacoesMedicas.TipoSanguineo = resultado[1].ToString();
                            paciente.InformacoesMedicas.Alergia = resultado[2].ToString();
                            paciente.InformacoesMedicas.Altura = Convert.ToDouble(resultado[3]);
                            paciente.InformacoesMedicas.Peso = Convert.ToDouble(resultado[4]);
                            paciente.Id = Convert.ToInt32(resultado[6]);
                            paciente.Nome = resultado[7].ToString();
                            paciente.Idade = Convert.ToInt32(resultado[8]);
                            paciente.DataNascimento = Convert.ToDateTime(resultado[9]);
                            paciente.Genero = resultado[10].ToString();
                          

                            pacientes.Add(paciente);
                        }

                    }

                    return pacientes;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao conectar no banco de dados", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return null;
                }
            }
        }
    }
}
