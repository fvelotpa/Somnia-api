using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimenti punti
/// </summary>
[PrimaryKey("codditt", "mp_progr")]
[Table("movpunti")]
[Index("mp_progr", Name = "movpunti_mp_progr")]
public partial class movpunti
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int mp_progr { get; set; }

    /// <summary>
    /// Causale descrittiva movimento : C=trasferimento carico; S=trasferimento scarico; A=accumulo punti; Z=azzeramento punti; R=ritiro premio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mp_causale { get; set; } = null!;

    /// <summary>
    /// Codice catalogo Premi
    /// </summary>
    public int mp_codrecp { get; set; }

    /// <summary>
    /// Codice Premio
    /// </summary>
    public int mp_codpre { get; set; }

    /// <summary>
    /// Codice Tessera
    /// </summary>
    public int mp_codtes { get; set; }

    /// <summary>
    /// Dataora movimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mp_dtormov { get; set; }

    /// <summary>
    /// Numero punti movimentati (con segno)
    /// </summary>
    public int mp_numpti { get; set; }

    /// <summary>
    /// Numeru punti movimentati (in valore assoluto)
    /// </summary>
    public int mp_numptida { get; set; }

    /// <summary>
    /// Progressivo del movimento collegato (nei trasferimenti)
    /// </summary>
    public int mp_movcoll { get; set; }

    /// <summary>
    /// Nome di chi ha ritirato il premio
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mp_nomerit { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mp_tipork { get; set; }

    /// <summary>
    /// Anno
    /// </summary>
    public short mp_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mp_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    public int mp_numdoc { get; set; }

    /// <summary>
    /// Descrizione movimento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mp_descr { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string mp_opnome { get; set; } = null!;
}
