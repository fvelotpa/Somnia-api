using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class EsameDelPiano
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public double ImpProd { get; set; }

    public double ImpCli { get; set; }

    public double ImpTrasf { get; set; }

    public double OrdProd { get; set; }

    public double OrdFor { get; set; }

    public double PropMRP { get; set; }

    public double? Progressivo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DataScad { get; set; }

    public short Maga { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? DescMaga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tipork { get; set; } = null!;

    public int CodConto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RagSocOrd { get; set; }

    public int? Anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Serie { get; set; } = null!;

    public int Numero { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DataDoc { get; set; }

    public int Riga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Dc_tipork { get; set; } = null!;

    public int Dc_Anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Dc_Serie { get; set; } = null!;

    public int Dc_numero { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Dc_DataScad { get; set; }

    public int Dc_Riga { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string Dc_Codart { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string OrdDescArt { get; set; } = null!;

    public double OrdQta { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string OrdEvaso { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    public int Colore { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string DataPosticipata { get; set; } = null!;

    public int ColoreFont { get; set; }

    public double Qta_res { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string CodArt { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? ar_descr { get; set; }

    public short? km_anno { get; set; }

    public double? consumo { get; set; }
}
