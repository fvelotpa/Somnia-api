using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZRD_P_EsamePiano")]
public partial class ZRD_P_EsamePiano
{
    [Key]
    public int Row { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codditt { get; set; }

    public double? ImpProd { get; set; }

    public double? ImpCli { get; set; }

    public double? ImpTrasf { get; set; }

    public double? OrdProd { get; set; }

    public double? OrdFor { get; set; }

    public double? PropMRP { get; set; }

    public double? Progressivo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataScad { get; set; }

    public int? Maga { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? DescMaga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tipork { get; set; }

    public int? CodConto { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? RagSocOrd { get; set; }

    public int? Anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Serie { get; set; }

    public int? Numero { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataDoc { get; set; }

    public double? Riga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Dc_tipork { get; set; }

    public int? Dc_Anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Dc_Serie { get; set; }

    public int? Dc_numero { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Dc_DataScad { get; set; }

    public double? Dc_Riga { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? Dc_Codart { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? OrdDescArt { get; set; }

    public double? OrdQta { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? OrdEvaso { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Email { get; set; }

    public int? Colore { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataPosticipata { get; set; }

    public int? ColoreFont { get; set; }

    public double? Qta_res { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? CodArt { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? ar_descr { get; set; }

    public int? km_anno { get; set; }

    public double? Consumo { get; set; }

    public int? For_1 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? DescFor_1 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Dataelab { get; set; }

    public double? Cons_DDT { get; set; }

    public double? ar_minord { get; set; }

    public double? ar_sublotto { get; set; }
}
