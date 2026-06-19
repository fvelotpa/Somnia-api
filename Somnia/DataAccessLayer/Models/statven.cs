using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Statistiche vendite/acquisti ecc.
/// </summary>
[Table("statven")]
[Index("sv_codart", "sv_anno", "sv_mese", "sv_tipork", "sv_magaz", "sv_conto", "sv_codage", "sv_causale", "sv_controp", "sv_codcfam", Name = "statven_SECKeyOld")]
public partial class statven
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id del record
    /// </summary>
    [Key]
    public int sv_progr { get; set; }

    /// <summary>
    /// Tipo rk V=vendite, A=acquisti K=scarichi prod P=car produzion S=altri scar C=altri car O=ordini f H=ord prod R=imp.cli Y=imp prod #=imp. comm.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sv_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short sv_anno { get; set; }

    /// <summary>
    /// Mese
    /// </summary>
    public short sv_mese { get; set; }

    /// <summary>
    /// Cod. Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sv_codart { get; set; } = null!;

    /// <summary>
    /// Magazzino
    /// </summary>
    public short sv_magaz { get; set; }

    /// <summary>
    /// Cod. cliente o fornitore
    /// </summary>
    public int sv_conto { get; set; }

    /// <summary>
    /// Cod. agente
    /// </summary>
    public short sv_codage { get; set; }

    /// <summary>
    /// cod. causale mag.
    /// </summary>
    public short sv_causale { get; set; }

    /// <summary>
    /// Contropartita
    /// </summary>
    public short sv_controp { get; set; }

    /// <summary>
    /// Cod. famiglia/linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string sv_codcfam { get; set; } = null!;

    /// <summary>
    /// Quantità cons.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sv_quant { get; set; }

    /// <summary>
    /// Valore cons.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sv_valore { get; set; }

    /// <summary>
    /// Valore cons. a prezzo listino
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sv_valprelist { get; set; }

    /// <summary>
    /// Valore provvigioni ag. 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sv_vprovv { get; set; }

    /// <summary>
    /// Valore provv. ag. 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sv_vprovv2 { get; set; }

    /// <summary>
    /// Quantità fatturata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sv_fquant { get; set; }

    /// <summary>
    /// Valore fatturato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sv_fvalore { get; set; }

    /// <summary>
    /// Valore fatturato a prezzi di listino
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sv_fvalprelist { get; set; }

    /// <summary>
    /// Valore provv. ag. 1 fatturato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sv_fvprovv { get; set; }

    /// <summary>
    /// Valore provv. ag. 2 fatturato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sv_fvprovv2 { get; set; }

    /// <summary>
    /// cod. destinazione
    /// </summary>
    public int sv_coddest { get; set; }

    /// <summary>
    /// cod. fase articolo
    /// </summary>
    public short sv_fase { get; set; }

    /// <summary>
    /// Importo provv. 3.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sv_vprovv3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sv_vprovv4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sv_vprovv5 { get; set; }

    /// <summary>
    /// Perc. 3.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sv_fvprovv3 { get; set; }

    /// <summary>
    /// Perc. 4.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sv_fvprovv4 { get; set; }

    /// <summary>
    /// Perc. 5.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sv_fvprovv5 { get; set; }
}
