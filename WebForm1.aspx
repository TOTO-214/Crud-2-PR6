<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="CRUD_2_PR6.WebForm1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Mantenimiento de Alumnos</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container mt-4">
            
            <div class="d-flex justify-content-end mb-3">
                <asp:HyperLink ID="lnkIrMaterias" runat="server" NavigateUrl="~/WebForm2.aspx" CssClass="btn btn-secondaryfw-bold">
                    Ir a Mantenimiento de Materias ➡️
                </asp:HyperLink>
            </div>

            <div class="card shadow-sm max-width mx-auto" style="max-width: 700px;">
                <div class="card-header bg-primary text-white">
                    <h3 class="card-title mb-0">Mantenimiento de Alumnos</h3>
                </div>
                <div class="card-body">
                    
                    <div class="row g-3">
                        <div class="col-md-8">
                            <label class="form-label fw-bold">Código Alumno (8 Caracteres):</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtCodigoAlumno" runat="server" CssClass="form-control" MaxLength="8"></asp:TextBox>
                                <asp:Button ID="btnSearch" runat="server" Text="🔍" CssClass="btn btn-outline-secondary" OnClick="btnSearch_Click" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-bold">Primer Nombre:</label>
                            <asp:TextBox ID="txtPrimerNombre" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label fw-bold">Segundo Nombre:</label>
                            <asp:TextBox ID="txtSegundoNombre" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-bold">Primer Apellido:</label>
                            <asp:TextBox ID="txtPrimerApellido" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label fw-bold">Segundo Apellido:</label>
                            <asp:TextBox ID="txtSegundoApellido" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                        </div>

                        <div class="col-md-4">
                            <label class="form-label fw-bold">Edad:</label>
                            <asp:TextBox ID="txtEdad" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                        <div class="col-md-8">
                            <label class="form-label fw-bold">Dirección:</label>
                            <asp:TextBox ID="txtDireccion" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                        </div>
                    </div>

                    <div class="mt-3 text-center">
                        <asp:Label ID="lblMensaje" runat="server" CssClass="fw-bold d-block my-2"></asp:Label>
                    </div>

                    <div class="d-flex justify-content-center gap-2 mt-4">
                        <asp:Button ID="btnNew" runat="server" Text="NEW" CssClass="btn btn-info text-white fw-bold" OnClick="btnNew_Click" />
                        <asp:Button ID="btnSave" runat="server" Text="SAVE" CssClass="btn btn-success fw-bold" OnClick="btnSave_Click" />
                        <asp:Button ID="btnUpdate" runat="server" Text="UPDATE" CssClass="btn btn-warning text-white fw-bold" OnClick="btnUpdate_Click" />
                        <asp:Button ID="btnDelete" runat="server" Text="DELETE" CssClass="btn btn-danger fw-bold" OnClick="btnDelete_Click" />
                        <asp:Button ID="btnShow" runat="server" Text="SHOW" CssClass="btn btn-primary fw-bold" OnClick="btnShow_Click" />
                    </div>

                </div>
            </div>

            <div class="mt-4 table-responsive">
                <asp:GridView ID="GridViewAlumnos" runat="server" CssClass="table table-striped table-bordered table-hover shadow-sm">
                </asp:GridView>
            </div>

        </div>
    </form>
</body>
</html>