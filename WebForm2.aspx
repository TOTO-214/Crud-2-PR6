<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="CRUD_2_PR6.WebForm2" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Mantenimiento de Materias</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container mt-4">
            
            <div class="d-flex justify-content-start mb-3">
                <asp:HyperLink ID="lnkIrAlumnos" runat="server" NavigateUrl="~/WebForm1.aspx" CssClass="btn btn-secondary fw-bold">
                    ⬅️ Volver a Mantenimiento de Alumnos
                </asp:HyperLink>
            </div>

            <div class="card shadow-sm mx-auto" style="max-width: 700px;">
                <div class="card-header bg-dark text-white">
                    <h3 class="card-title mb-0">Mantenimiento de Materias</h3>
                </div>
                <div class="card-body">
                    
                    <div class="row g-3">
                        <div class="col-md-8">
                            <label class="form-label fw-bold">Código Materia (5 Caracteres):</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtCodigoMateria" runat="server" CssClass="form-control" MaxLength="5"></asp:TextBox>
                                <asp:Button ID="btnSearch" runat="server" Text="🔍" CssClass="btn btn-outline-secondary" OnClick="btnSearch_Click" />
                            </div>
                        </div>

                        <div class="col-md-12">
                            <label class="form-label fw-bold">Nombre de la Materia:</label>
                            <asp:TextBox ID="txtNombreMateria" runat="server" CssClass="form-control" MaxLength="25"></asp:TextBox>
                        </div>

                        <div class="col-md-4">
                            <label class="form-label fw-bold">Unidades Valorativas (UV):</label>
                            <asp:TextBox ID="txtUV" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>

                        <div class="col-md-12">
                            <label class="form-label fw-bold">Prerrequisitos:</label>
                            <asp:TextBox ID="txtPrerequisitos" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="150"></asp:TextBox>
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
                <asp:GridView ID="GridViewMaterias" runat="server" CssClass="table table-dark table-striped table-bordered table-hover shadow-sm">
                </asp:GridView>
            </div>

        </div>
    </form>
</body>
</html>