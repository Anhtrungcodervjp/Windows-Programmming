using Microsoft.Data.SqlClient;

class MY_DB
{
    // Khai báo kết nối
    SqlConnection con = new SqlConnection(
        @"Data Source=DESKTOP-1L2CJDT\MSSQLSERVER01;Initial Catalog=myDB;Integrated Security=True;TrustServerCertificate=True"
    );

    // Lấy connection
    public SqlConnection conn
    {
        get { return con; }
    }

    // Mở kết nối
    public void openConnection()
    {
        if (con.State == System.Data.ConnectionState.Closed)
            con.Open();
    }

    // Đóng kết nối
    public void closeConnection()
    {
        if (con.State == System.Data.ConnectionState.Open)
            con.Close();
    }
}