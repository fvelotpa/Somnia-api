using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "fd_anno", "fd_serie", "fd_numdoc", "codditt")]
[Table("TTGEGNNP")]
public partial class TTGEGNNP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short fd_anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string fd_serie { get; set; } = null!;

    [Key]
    public int fd_numdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime fd_datdoc { get; set; }

    public int fd_conto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? fd_descr { get; set; }

    [Column(TypeName = "money")]
    public decimal fd_totdoc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string fd_flsel { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string fd_soloasa { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string fd_tdflevas { get; set; } = null!;

    public short fd_codpaga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? fd_despaga { get; set; }

    public short fd_codtpbf { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? fd_destpbf { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? fd_datcons { get; set; }

    /// <summary>
    /// Tipo Documento ordine produzione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fd_optipo { get; set; } = null!;

    /// <summary>
    /// Anno o.p.
    /// </summary>
    public short fd_opanno { get; set; }

    /// <summary>
    /// Serie o.p.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string fd_opserie { get; set; } = null!;

    /// <summary>
    /// Numero o.p.
    /// </summary>
    public int fd_opnum { get; set; }

    /// <summary>
    /// Tipo documento destinazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fd_detipork { get; set; } = null!;

    /// <summary>
    /// Serie documento destinazione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string fd_deserie { get; set; } = null!;

    /// <summary>
    /// Modello documento destinazione
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? fd_demodello { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fd_tipork { get; set; } = null!;
}
