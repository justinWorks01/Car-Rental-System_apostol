Imports MySql.Data.MySqlClient

Public Class Form1

    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand


    Private Sub LoadRentals()
        conn = New MySqlConnection
        conn.ConnectionString = "server=localhost; userid=root; password=root;  database='car rental system'"
        Dim query As String = "SELECT * FROM car_rental_system_tbl"

        Using conn As New MySqlConnection()
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            dgvRentals.DataSource = table
        End Using
    End Sub


    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadRentals()
    End Sub



    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        conn = New MySqlConnection

        Dim query As String = "INSERT INTO FROM car_rental_system_tbl (name, age, email) VALUES (@name, @age, @email)"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root;  database='car rental system'")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@name", txtID.Text)
                    cmd.Parameters.AddWithValue("@age", txtCarModel.Text)
                    cmd.Parameters.AddWithValue("@email", txtRenterName.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record Inserted Successfully")
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

        LoadRentals()
    End Sub



    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        conn = New MySqlConnection

        Dim query As String = "UPDATE FROM car_rental_system_tbl WHERE rental_id=@id"


        Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database='car rental system'")
            conn.Open()

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtID.Text)
                cmd.Parameters.AddWithValue("@model", txtCarModel.Text)
                cmd.Parameters.AddWithValue("@renter", txtRenterName.Text)
                cmd.Parameters.AddWithValue("@startdate", dtStart.Value)
                cmd.Parameters.AddWithValue("@enddate", dtEnd.Value)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Rental updated successfully!")
            End Using
        End Using

        LoadRentals()
    End Sub



    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        Dim query As String = "DELETE FROM car_rental_system_tbl WHERE id=@id"

        Using conn As New MySqlConnection()
            conn.Open()

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", txtID.Text)
                cmd.ExecuteNonQuery()

                MessageBox.Show("Rental deleted successfully!")
            End Using
        End Using

        LoadRentals()
    End Sub



    Private Sub dgvRentals_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRentals.CellClick

        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvRentals.Rows(e.RowIndex)

            txtID.Text = row.Cells("rental_id").Value.ToString()
            txtCarModel.Text = row.Cells("car_model").Value.ToString()
            txtRenterName.Text = row.Cells("renter_name").Value.ToString()
            dtStart.Value = CDate(row.Cells("start_date").Value)
            dtEnd.Value = CDate(row.Cells("end_date").Value)
        End If

    End Sub

    Private Sub Buttonconnect_Click(sender As Object, e As EventArgs) Handles Buttonconnect.Click
        conn = New MySqlConnection
        conn.ConnectionString = "server=localhost; userid=root; password=root;  database='car rental system'"

        Try
            conn.Open()
            MessageBox.Show("Connected")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub
End Class
