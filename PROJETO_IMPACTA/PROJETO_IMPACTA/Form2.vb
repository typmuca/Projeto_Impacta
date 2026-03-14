Imports System.Data.SQLite

Public Class Form2
    Private conexao As SQLiteConnection

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conexao = cria_conexao()
        txt_id_aluno.Focus()
        cmd_turma.Items.Clear()

        cmd_turma.Items.Add("1º Informática")
        cmd_turma.Items.Add("2º Informática")
        cmd_turma.Items.Add("3º Informática")

    End Sub

    Private Sub ProfessorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProfessorToolStripMenuItem.Click
        Me.Hide()
        Dim form3 As New Form3()
        form3.Show()
    End Sub

    Private Sub SairToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SairToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub btn_adicionar_Click(sender As Object, e As EventArgs) Handles btn_adicionar.Click
        Dim insert_usuarios As String = "INSERT INTO usuarios (usuario, senha, nome, turma, user_level, id_usuario) VALUES (@usuario, @senha, @nome, @turma, @user_level, @id_usuario)"
        Dim insert_logins As String = "INSERT INTO logins (usuario, senha, user_level, ativo, id_usuario) VALUES (@usuario, @senha, @user_level, @ativo, @id_usuario)"

        Try
            ' Inserir o novo aluno na tabela usuarios com um valor temporário para id_usuario
            Dim comando_usuarios As New SQLiteCommand(insert_usuarios, conexao)
            comando_usuarios.Parameters.AddWithValue("@usuario", txt_usuario_aluno.Text)
            comando_usuarios.Parameters.AddWithValue("@senha", txt_senha_aluno.Text)
            comando_usuarios.Parameters.AddWithValue("@nome", txt_nome_aluno.Text)
            comando_usuarios.Parameters.AddWithValue("@turma", cmd_turma.Text)
            comando_usuarios.Parameters.AddWithValue("@user_level", 1)
            comando_usuarios.Parameters.AddWithValue("@id_usuario", -1) ' Valor temporário

            comando_usuarios.ExecuteNonQuery()

            ' Obter o ID gerado automaticamente
            Dim idAluno As Integer
            Dim comandoId As New SQLiteCommand("SELECT last_insert_rowid()", conexao)
            idAluno = Convert.ToInt32(comandoId.ExecuteScalar())

            ' Atualizar o campo id_usuario na tabela usuarios com o valor correto
            Dim update_usuarios As String = "UPDATE usuarios SET id_usuario = @id_usuario WHERE id = @id"
            Dim comandoUpdateUsuarios As New SQLiteCommand(update_usuarios, conexao)
            comandoUpdateUsuarios.Parameters.AddWithValue("@id_usuario", idAluno)
            comandoUpdateUsuarios.Parameters.AddWithValue("@id", idAluno)

            comandoUpdateUsuarios.ExecuteNonQuery()

            ' Inserir o registro na tabela logins com o valor correto do id_usuario
            Dim comando_logins As New SQLiteCommand(insert_logins, conexao)
            comando_logins.Parameters.AddWithValue("@usuario", txt_usuario_aluno.Text)
            comando_logins.Parameters.AddWithValue("@senha", txt_senha_aluno.Text)
            comando_logins.Parameters.AddWithValue("@user_level", 1)
            comando_logins.Parameters.AddWithValue("@ativo", 1)
            comando_logins.Parameters.AddWithValue("@id_usuario", idAluno)

            comando_logins.ExecuteNonQuery()

            txt_id_aluno.Text = idAluno.ToString()

            MessageBox.Show("Registros inseridos com sucesso!")

        Catch ex As Exception
            MessageBox.Show("Erro ao inserir registros: " & ex.Message)
        End Try
    End Sub
    Private Sub btn_limpar_Click(sender As Object, e As EventArgs) Handles btn_limpar.Click
        txt_id_aluno.Text = String.Empty
        txt_nome_aluno.Text = String.Empty
        txt_senha_aluno.Text = String.Empty
        txt_usuario_aluno.Text = String.Empty
        lbl_ativo.Text = String.Empty
        cmd_turma.Items.Clear()
        cmd_turma.Items.Add("")
        cmd_turma.Items.Add("1º Informática")
        cmd_turma.Items.Add("2º Informática")
        cmd_turma.Items.Add("3º Informática")
        cmd_turma.SelectedIndex = 0
    End Sub

    Private Sub cmd_turma_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmd_turma.SelectedIndexChanged
    End Sub

End Class
