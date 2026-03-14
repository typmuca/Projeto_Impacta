Imports System.Data.SQLite
Public Class Form3
    Private conexao As SQLiteConnection
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conexao = cria_conexao()
    End Sub

    Private Sub AlunoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AlunoToolStripMenuItem.Click
        Me.Hide()
        Dim form2 As New Form2()
        form2.Show()
    End Sub

    Private Sub SairToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SairToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub btn_limpar_Click_1(sender As Object, e As EventArgs) Handles btn_limpar.Click
        txt_id_aluno.Text = String.Empty
        txt_nome_aluno.Text = String.Empty
        txt_senha_aluno.Text = String.Empty
        txt_usuario_aluno.Text = String.Empty
        lbl_ativo.Text = String.Empty
    End Sub

    Private Sub btn_adicionar_Click_1(sender As Object, e As EventArgs) Handles btn_adicionar.Click
        Dim insert_usuarios As String = "INSERT INTO professores (usuario, senha, nome, user_level) VALUES (@usuario, @senha, @nome, @user_level)"
        Dim insert_logins As String = "INSERT INTO logins (usuario, senha, user_level, ativo, id_usuario) VALUES (@usuario, @senha, @user_level, @ativo, @id_usuario)"

        Try
            Dim comando_usuarios As New SQLiteCommand(insert_usuarios, conexao)
            comando_usuarios.Parameters.AddWithValue("@usuario", txt_usuario_aluno.Text)
            comando_usuarios.Parameters.AddWithValue("@senha", txt_senha_aluno.Text)
            comando_usuarios.Parameters.AddWithValue("@nome", txt_nome_aluno.Text)
            comando_usuarios.Parameters.AddWithValue("@user_level", 2)

            comando_usuarios.ExecuteNonQuery()

            Dim idAluno As Integer
            Dim comandoId As New SQLiteCommand("SELECT last_insert_rowid()", conexao)
            idAluno = Convert.ToInt32(comandoId.ExecuteScalar())

            Dim update_usuarios As String = "UPDATE professores SET id_usuario = @id_usuario WHERE id = @id"
            Dim comandoUpdateUsuarios As New SQLiteCommand(update_usuarios, conexao)
            comandoUpdateUsuarios.Parameters.AddWithValue("@id_usuario", idAluno)
            comandoUpdateUsuarios.Parameters.AddWithValue("@id", idAluno)

            comandoUpdateUsuarios.ExecuteNonQuery()

            Dim comando_logins As New SQLiteCommand(insert_logins, conexao)
            comando_logins.Parameters.AddWithValue("@usuario", txt_usuario_aluno.Text)
            comando_logins.Parameters.AddWithValue("@senha", txt_senha_aluno.Text)
            comando_logins.Parameters.AddWithValue("@user_level", 2)
            comando_logins.Parameters.AddWithValue("@ativo", 1)
            comando_logins.Parameters.AddWithValue("@id_usuario", idAluno)

            comando_logins.ExecuteNonQuery()

            txt_id_aluno.Text = idAluno.ToString()

            MessageBox.Show("Registros inseridos com sucesso!")

        Catch ex As Exception
            MessageBox.Show("Erro ao inserir registros: " & ex.Message)
        End Try
    End Sub

End Class