using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "sc_conto", "sc_annpar", "sc_alfpar", "sc_numpar", "sc_numrata", "sc_integr", "sc_codstpg")]
[Table("TTSTRECL")]
public partial class TTSTRECL
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int sc_conto { get; set; }

    [Key]
    public short sc_annpar { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfpar { get; set; } = null!;

    [Key]
    public int sc_numpar { get; set; }

    [Key]
    public short sc_numrata { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string sc_integr { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal sc_importo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime sc_datsca { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? sc_datdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? sc_datapag { get; set; }

    public short sc_codpaga { get; set; }

    public short sc_tippaga { get; set; }

    [Key]
    public short sc_codstpg { get; set; }

    public int sc_ggprev { get; set; }

    public int sc_ggeff { get; set; }

    [Column(TypeName = "money")]
    public decimal sc_sommat1 { get; set; }

    [Column(TypeName = "money")]
    public decimal sc_sommat2 { get; set; }

    /// <summary>
    /// anno corrente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_fatturatoa { get; set; }

    /// <summary>
    /// anno precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_fatturatoap { get; set; }

    /// <summary>
    /// mese corrente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_fatturatom { get; set; }

    /// <summary>
    /// mese precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_fatturatomp { get; set; }

    /// <summary>
    /// anno corrente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_maturatoa { get; set; }

    /// <summary>
    /// anno precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_maturatoap { get; set; }

    /// <summary>
    /// mese corrente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_maturatom { get; set; }

    /// <summary>
    /// mese precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_maturatomp { get; set; }

    /// <summary>
    /// anno corrente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_incassatoa { get; set; }

    /// <summary>
    /// anno precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_incassatoap { get; set; }

    /// <summary>
    /// mese corrente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_incassatom { get; set; }

    /// <summary>
    /// mese precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_incassatomp { get; set; }

    /// <summary>
    /// anno corrente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_insolutoa { get; set; }

    /// <summary>
    /// anno precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_insolutoap { get; set; }

    /// <summary>
    /// mese corrente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_insolutom { get; set; }

    /// <summary>
    /// mese precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_insolutomp { get; set; }

    /// <summary>
    /// anno corrente - campo libero non utilizzato da NTS
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_liberoa { get; set; }

    /// <summary>
    /// anno precedente - campo libero non utilizzato da NTS
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_liberoap { get; set; }

    /// <summary>
    /// mese corrente - campo libero non utilizzato da NTS
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_liberom { get; set; }

    /// <summary>
    /// mese precedente - campo libero non utilizzato da NTS
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_liberomp { get; set; }
}
