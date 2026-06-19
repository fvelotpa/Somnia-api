using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("zzproject")]
public partial class zzproject
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int instid { get; set; }

    [Key]
    public int zp_progr { get; set; }

    /// <summary>
    /// Fase/Articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string zp_tiporiga { get; set; } = null!;

    /// <summary>
    /// tipo rk
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string zp_tipork { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    public short zp_anno { get; set; }

    /// <summary>
    /// serie ordine lav.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string zp_serie { get; set; } = null!;

    /// <summary>
    /// n. ordine di lav.
    /// </summary>
    public int zp_numord { get; set; }

    /// <summary>
    /// riga ordine di lavoraz.
    /// </summary>
    public int zp_riga { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    public short zp_fase { get; set; }

    /// <summary>
    /// tipo messaggio: 1-aggiornamento, 2 errore, 3 info
    /// </summary>
    public short zp_tipo { get; set; }

    /// <summary>
    /// testo del messaggio
    /// </summary>
    [Unicode(false)]
    public string? zp_test { get; set; }

    /// <summary>
    /// aggiorna la base dati
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string zp_flag { get; set; } = null!;

    /// <summary>
    /// tempo totale di attrzzaggio previsto old
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal zp_tempattpro { get; set; }

    /// <summary>
    /// tempo totale di esecuzione previsto old
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal zp_tempesepro { get; set; }

    /// <summary>
    /// tempo totale di attrzzaggio disimpegnato old
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal zp_tempatteeso { get; set; }

    /// <summary>
    /// tempo totale di esecuzione disimpegnato old
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal zp_tempeseeso { get; set; }

    /// <summary>
    /// tempo totale di attrzzaggio previsto new
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal zp_tempattprn { get; set; }

    /// <summary>
    /// tempo totale di esecuzione previsto new
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal zp_tempeseprn { get; set; }

    /// <summary>
    /// tempo totale di attrzzaggio disimpegnato new
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal zp_tempatteesn { get; set; }

    /// <summary>
    /// tempo totale di esecuzione disimpegnato new
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal zp_tempeseesn { get; set; }

    /// <summary>
    /// Nome del task
    /// </summary>
    [StringLength(200)]
    [Unicode(false)]
    public string? zp_nametask { get; set; }

    public int zp_codlavoo { get; set; }

    public int zp_codlavon { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? zp_datconso { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? zp_datconsn { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? zp_datmino { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? zp_datminn { get; set; }

    /// <summary>
    /// Cod. stabilimento
    /// </summary>
    public short zp_codstab { get; set; }
}
