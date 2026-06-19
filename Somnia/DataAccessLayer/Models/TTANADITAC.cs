using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt")]
[Table("TTANADITAC")]
public partial class TTANADITAC
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Data inizio prestazioni
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ac_dtinipre { get; set; }

    /// <summary>
    /// Data fine   prestazioni
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ac_dtfinpre { get; set; }

    /// <summary>
    /// Intestazione su bollati                   ? (S/N/P_rova)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_flintbol { get; set; } = null!;

    /// <summary>
    /// Libro giornale continuo a fine anno ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_flgiobol { get; set; } = null!;

    /// <summary>
    /// Riferimenti bollato su registri IVA   ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_flrifboi { get; set; } = null!;

    /// <summary>
    /// Tipo rinumerazioni registrazioni       (0=no / 1-9)
    /// </summary>
    public short ac_tprinreg { get; set; }

    /// <summary>
    /// Descrizioni causali su bollato            (0=no / 1-4)
    /// </summary>
    public short ac_tpdesbol { get; set; }

    /// <summary>
    /// Stampa descrizioni aggiuntive          (0=no / 1-8)
    /// </summary>
    public short ac_tpdesagg { get; set; }

    /// <summary>
    /// codice aliquota IVA prioritaria     [tabciva]
    /// </summary>
    public short ac_cdtivapri { get; set; }

    /// <summary>
    /// Nome file xls per riclass. Cee
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ac_xlscee { get; set; }

    /// <summary>
    /// Nome file xls per riclassificato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ac_xlsric { get; set; }

    /// <summary>
    /// Chiedi sempre (su costi e ricavi) punto/attività S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_cespint { get; set; } = null!;

    /// <summary>
    /// Gest. percip./ritenute integrata con CG S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_percint { get; set; } = null!;

    /// <summary>
    /// Vecchia gest. iva esigibilità differita (vecchia = rel 8) ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_gesived { get; set; } = null!;

    /// <summary>
    /// Gest. effetti con chiusura cliente ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_gestefcc { get; set; } = null!;

    /// <summary>
    /// Gest. stanziamenti ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_geststanz { get; set; } = null!;
}
