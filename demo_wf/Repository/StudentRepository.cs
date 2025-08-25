//using demo_wf.DataObject;
//using demo_wf.DbConnection;
//using demo_wf.Service;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace demo_wf.Repository
//{
//    public class StudentRepository
//    {

//        public List<Student> Student_GetList()
//        {
//            var students = new List<Student>();

//            try
//            {
//                var connectionDb = new SqlServerConnection().GetConnection();

//                var sqlCommand = new SqlCommand("select Id, Name, Gender, Birthday, Password from Student;", connectionDb);

//                using (var reader = sqlCommand.ExecuteReader())
//                {
//                    while (reader.Read())
//                    {
//                        var student = new Student
//                        {
//                            Id = reader.GetInt32(0),
//                            Name = reader.GetString(1),
//                            Gender = reader.GetString(2),
//                            Birthday = reader.GetDateTime(3)
//                        };

//                        students.Add(student);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Lỗi khi load data: {ex.Message}");
//            }

//            return students;
//        }

//        public int Student_Insert(Student_Insert student)
//        {
//            int newId = 0;

//            using (var connectionDb = new SqlServerConnection().GetConnection())
//            {
//                using (var sqlCommand = new SqlCommand("SP_Student_Insert", connectionDb))
//                {
//                    sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

//                    sqlCommand.Parameters.AddWithValue("@Name", student.Name);
//                    sqlCommand.Parameters.AddWithValue("@Gender", student.Gender);
//                    sqlCommand.Parameters.AddWithValue("@Birthday", student.Birthday);

//                    var outParam = new SqlParameter("@NewStudentId", System.Data.SqlDbType.Int)
//                    {
//                        Direction = System.Data.ParameterDirection.Output
//                    };
//                    sqlCommand.Parameters.Add(outParam);

//                    sqlCommand.ExecuteNonQuery();

//                    // Lấy giá trị từ biến output
//                    newId = (int)outParam.Value;
//                }
//            }

//            return newId;
//        }

//        public int Student_Delete(int studentId)
//        {
//            using (var connectionDb = new SqlServerConnection().GetConnection())
//            {
//                using (var sqlCommand = new SqlCommand("SP_Student_Delete", connectionDb))
//                {
//                    sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
//                    sqlCommand.Parameters.AddWithValue("@StudentId", studentId);
//                    var outParam = new SqlParameter("@RowCount", System.Data.SqlDbType.Int)
//                    {
//                        Direction = System.Data.ParameterDirection.Output
//                    };
//                    sqlCommand.Parameters.Add(outParam);
//                    sqlCommand.ExecuteNonQuery();

//                    // Lấy giá trị từ biến output
//                    return (int)outParam.Value;
//                }
//            }
//        }

//        public async Task<List<Student>> Student_GetListAsync()
//        {
//            var students = new List<Student>();

//            try
//            {
//                using (var connectionDb = new SqlServerConnection().GetConnection())
//                {
//                    var sqlCommand = new SqlCommand("select Id, Name, Gender, Birthday, UserName, Password from Student;", connectionDb);

//                    using (var reader = await sqlCommand.ExecuteReaderAsync())
//                    {
//                        while (await reader.ReadAsync())
//                        {
//                            var student = new Student
//                            {
//                                Id = reader.GetInt32(0),
//                                Name = reader.GetString(1),
//                                Gender = reader.GetString(2),
//                                Birthday = reader.GetDateTime(3),
//                                UserName = reader.IsDBNull(4) ? null : reader.GetString(4),
//                                Password = reader.IsDBNull(5) ? null : reader.GetString(5)
//                            };
//                            students.Add(student);
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Lỗi khi load data: {ex.Message}");
//            }

//            return students;
//        }

//        public async Task<int> Student_InsertAsync(Student_Insert student)
//        {
//            int newId = 0;

//            using (var connectionDb = new SqlServerConnection().GetConnection())
//            {
//                using (var sqlCommand = new SqlCommand("SP_Student_Insert", connectionDb))
//                {
//                    sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
//                    sqlCommand.Parameters.AddWithValue("@Name", student.Name);
//                    sqlCommand.Parameters.AddWithValue("@Gender", student.Gender);
//                    sqlCommand.Parameters.AddWithValue("@Birthday", student.Birthday);

//                    var outParam = new SqlParameter("@NewStudentId", System.Data.SqlDbType.Int)
//                    {
//                        Direction = System.Data.ParameterDirection.Output
//                    };
//                    sqlCommand.Parameters.Add(outParam);

//                    await sqlCommand.ExecuteNonQueryAsync();
//                    newId = (int)outParam.Value;
//                }
//            }

//            return newId;
//        }

//        public async Task<int> Student_BulkInsertAsync(List<Student_Insert> students)
//        {
//            int rowCount = 0;
//            using (var connectionDb = new SqlServerConnection().GetConnection())
//            {
//                using (var transaction = connectionDb.BeginTransaction())
//                {
//                    try
//                    {
//                        if (students != null && students.Count > 0)
//                        {
//                            using (var bulkCopy = new SqlBulkCopy(connectionDb, SqlBulkCopyOptions.Default, transaction))
//                            {
//                                bulkCopy.DestinationTableName = "Student";
//                                bulkCopy.ColumnMappings.Add("Name", "Name");
//                                bulkCopy.ColumnMappings.Add("Gender", "Gender");
//                                bulkCopy.ColumnMappings.Add("Birthday", "Birthday");

//                                var dataTable = new DataTable();
//                                dataTable.Columns.Add("Name", typeof(string));
//                                dataTable.Columns.Add("Gender", typeof(string));
//                                dataTable.Columns.Add("Birthday", typeof(DateTime));

//                                foreach (var student in students)
//                                {
//                                    dataTable.Rows.Add(student.Name, student.Gender, student.Birthday);
//                                }

//                                await bulkCopy.WriteToServerAsync(dataTable);
//                                rowCount = dataTable.Rows.Count;
//                            }
//                        }

//                        transaction.Commit();
//                    }
//                    catch (Exception ex)
//                    {
//                        transaction.Rollback();
//                        MessageBox.Show($"Lỗi khi thực hiện bulk insert: {ex.Message}");
//                        throw;
//                    }
//                }
//            }

//            return rowCount;
//        }

//        public async Task<int> Student_DeleteAsync(int studentId)
//        {
//            using (var connectionDb = new SqlServerConnection().GetConnection())
//            {
//                using (var sqlCommand = new SqlCommand("SP_Student_Delete", connectionDb))
//                {
//                    sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
//                    sqlCommand.Parameters.AddWithValue("@StudentId", studentId);
//                    var outParam = new SqlParameter("@RowCount", System.Data.SqlDbType.Int)
//                    {
//                        Direction = System.Data.ParameterDirection.Output
//                    };
//                    sqlCommand.Parameters.Add(outParam);
//                    await sqlCommand.ExecuteNonQueryAsync();
//                    return (int)outParam.Value;
//                }
//            }
//        }

//        public async Task<int> Student_BulkDeleteAsync(List<int> studentIds)
//        {
//            int rowCount = 0;

//            using (var connectionDb = new SqlServerConnection().GetConnection())
//            {
//                await connectionDb.OpenAsync();
//                using (var transaction = connectionDb.BeginTransaction())
//                {
//                    try
//                    {
//                        using (var sqlCommand = new SqlCommand("SP_Student_BulkDelete", connectionDb, transaction))
//                        {
//                            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
//                            sqlCommand.Parameters.AddWithValue("@StudentIds", string.Join(",", studentIds));
//                            var outParam = new SqlParameter("@RowCount", System.Data.SqlDbType.Int)
//                            {
//                                Direction = System.Data.ParameterDirection.Output
//                            };
//                            sqlCommand.Parameters.Add(outParam);

//                            await sqlCommand.ExecuteNonQueryAsync();
//                            rowCount = (int)outParam.Value;

//                            transaction.Commit();
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        transaction.Rollback();
//                        MessageBox.Show($"Lỗi khi thực hiện bulk delete: {ex.Message}");
//                        throw;
//                    }
//                }
//            }

//            return rowCount;
//        }

//        public async Task<int> Student_BulkUpdateAsync(List<Student> students)
//        {
//            int rowCount = 0;

//            using (var connectionDb = new SqlServerConnection().GetConnection())
//            {
//                using (var transaction = connectionDb.BeginTransaction())
//                {
//                    try
//                    {
//                        using (var sqlCommand = new SqlCommand("SP_Student_BulkUpdate", connectionDb, transaction))
//                        {
//                            sqlCommand.CommandType = CommandType.StoredProcedure;

//                            // Tạo DataTable để truyền vào Table-Valued Parameter
//                            var dataTable = new DataTable();
//                            dataTable.Columns.Add("Id", typeof(int));
//                            dataTable.Columns.Add("Name", typeof(string));
//                            dataTable.Columns.Add("Gender", typeof(string));
//                            dataTable.Columns.Add("Birthday", typeof(DateTime));

//                            foreach (var student in students)
//                            {
//                                dataTable.Rows.Add(student.Id, student.Name, student.Gender, student.Birthday);
//                            }

//                            // Thêm tham số Table-Valued Parameter
//                            var parameter = sqlCommand.Parameters.AddWithValue("@Students", dataTable);
//                            parameter.SqlDbType = SqlDbType.Structured;
//                            parameter.TypeName = "StudentTableType";

//                            // Thêm tham số output
//                            var outParam = new SqlParameter("@RowCount", SqlDbType.Int)
//                            {
//                                Direction = ParameterDirection.Output
//                            };
//                            sqlCommand.Parameters.Add(outParam);

//                            await sqlCommand.ExecuteNonQueryAsync();
//                            rowCount = (int)outParam.Value;

//                            transaction.Commit();
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        transaction.Rollback();
//                        MessageBox.Show($"Lỗi khi thực hiện bulk update: {ex.Message}");
//                        throw;
//                    }
//                }
//            }

//            return rowCount;
//        }

//        public async Task<(int Inserted, int Updated, int Deleted)> SaveAllAsync(
//            List<Student_Insert> studentsToInsert,
//            List<Student> studentsToUpdate,
//            List<int> studentIdsToDelete)
//        {
//            int insertedCount = 0, updatedCount = 0, deletedCount = 0;

//            using (var connectionDb = new SqlServerConnection().GetConnection())
//            {
//                using (var transaction = connectionDb.BeginTransaction())
//                {
//                    try
//                    {
//                        // 1. Bulk Insert
//                        if (studentsToInsert != null && studentsToInsert.Count > 0)
//                        {
//                            using (var bulkCopy = new SqlBulkCopy(connectionDb, SqlBulkCopyOptions.Default, transaction))
//                            {
//                                bulkCopy.DestinationTableName = "Student";
//                                bulkCopy.ColumnMappings.Add("Name", "Name");
//                                bulkCopy.ColumnMappings.Add("Gender", "Gender");
//                                bulkCopy.ColumnMappings.Add("Birthday", "Birthday");
//                                bulkCopy.ColumnMappings.Add("UserName", "UserName");
//                                bulkCopy.ColumnMappings.Add("Password", "Password");

//                                var dataTable = new DataTable();
//                                dataTable.Columns.Add("Name", typeof(string));
//                                dataTable.Columns.Add("Gender", typeof(string));
//                                dataTable.Columns.Add("Birthday", typeof(DateTime));
//                                dataTable.Columns.Add("UserName", typeof(string));
//                                dataTable.Columns.Add("Password", typeof(string));

//                                foreach (var student in studentsToInsert)
//                                {
//                                    var hashedPassword = HashingService.HashPassword(student.Password);
//                                    dataTable.Rows.Add(student.Name, student.Gender, student.Birthday, student.UserName, hashedPassword);
//                                }

//                                await bulkCopy.WriteToServerAsync(dataTable);
//                                insertedCount = dataTable.Rows.Count;
//                            }
//                        }

//                        // 2. Bulk Update
//                        if (studentsToUpdate != null && studentsToUpdate.Count > 0)
//                        {
//                            using (var sqlCommand = new SqlCommand("SP_Student_BulkUpdate", connectionDb, transaction))
//                            {
//                                sqlCommand.CommandType = CommandType.StoredProcedure;

//                                var dataTable = new DataTable();
//                                dataTable.Columns.Add("Id", typeof(int));
//                                dataTable.Columns.Add("Name", typeof(string));
//                                dataTable.Columns.Add("Gender", typeof(string));
//                                dataTable.Columns.Add("Birthday", typeof(DateTime));

//                                foreach (var student in studentsToUpdate)
//                                {
//                                    dataTable.Rows.Add(student.Id, student.Name, student.Gender, student.Birthday);
//                                }

//                                var parameter = sqlCommand.Parameters.AddWithValue("@Students", dataTable);
//                                parameter.SqlDbType = SqlDbType.Structured;
//                                parameter.TypeName = "StudentTableType";

//                                var outParam = new SqlParameter("@RowCount", SqlDbType.Int)
//                                {
//                                    Direction = ParameterDirection.Output
//                                };
//                                sqlCommand.Parameters.Add(outParam);

//                                await sqlCommand.ExecuteNonQueryAsync();
//                                updatedCount = (int)outParam.Value;
//                            }
//                        }

//                        // 3. Bulk Delete
//                        if (studentIdsToDelete != null && studentIdsToDelete.Count > 0)
//                        {
//                            using (var sqlCommand = new SqlCommand("SP_Student_BulkDelete", connectionDb, transaction))
//                            {
//                                sqlCommand.CommandType = CommandType.StoredProcedure;
//                                sqlCommand.Parameters.AddWithValue("@StudentIds", string.Join(",", studentIdsToDelete));
//                                var outParam = new SqlParameter("@RowCount", SqlDbType.Int)
//                                {
//                                    Direction = ParameterDirection.Output
//                                };
//                                sqlCommand.Parameters.Add(outParam);

//                                await sqlCommand.ExecuteNonQueryAsync();
//                                deletedCount = (int)outParam.Value;
//                            }
//                        }

//                        // Commit transaction nếu tất cả thành công
//                        transaction.Commit();
//                    }
//                    catch (Exception ex)
//                    {
//                        transaction.Rollback();
//                        MessageBox.Show($"Lỗi khi thực hiện save all: {ex.Message}");
//                        throw;
//                    }
//                }
//            }

//            return (insertedCount, updatedCount, deletedCount);
//        }
//    }
//}
