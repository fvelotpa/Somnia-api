using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Risorse e Contatti (persone e non)
/// </summary>
[PrimaryKey("tb_codcont", "codditt")]
[Table("tabcont")]
public partial class tabcont
{
    /// <summary>
    /// cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. contatto
    /// </summary>
    [Key]
    public int tb_codcont { get; set; }

    /// <summary>
    /// cognome/denominazione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_descont { get; set; } = null!;

    /// <summary>
    /// nome
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_descont2 { get; set; }

    /// <summary>
    /// titolo (ing, ecc)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_titolo { get; set; }

    /// <summary>
    /// telefono (privato)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? tb_telef { get; set; }

    /// <summary>
    /// fax (privato)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? tb_fax { get; set; }

    /// <summary>
    /// ind. privato di posta el.
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_email { get; set; }

    /// <summary>
    /// Indirizzo abitazione
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? tb_indir { get; set; }

    /// <summary>
    /// cap abitazione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tb_cap { get; set; }

    /// <summary>
    /// Città, abitazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_citta { get; set; }

    /// <summary>
    /// Provincia, abitazione
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_prov { get; set; }

    /// <summary>
    /// Stato abitazione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_stato { get; set; }

    /// <summary>
    /// Persona fisica (N=dipartimento, ecc)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_persf { get; set; } = null!;

    /// <summary>
    /// Data di nascita
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datnasc { get; set; }

    /// <summary>
    /// sesso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_sesso { get; set; } = null!;

    /// <summary>
    /// Data assunzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dipdatass { get; set; }

    /// <summary>
    /// Data licenziamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dipdatlic { get; set; }

    /// <summary>
    /// cod. centro di CA
    /// </summary>
    public short tb_codcena { get; set; }

    /// <summary>
    /// Link con altre tabelle : N=nessuno, O=operai, C=centri di lavoro, A=agente, V=vettore, P=approvvig.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_links { get; set; } = null!;

    /// <summary>
    /// cod. operaio
    /// </summary>
    public short tb_codcope { get; set; }

    /// <summary>
    /// cod. centro di lavoro
    /// </summary>
    public short tb_codcent { get; set; }

    /// <summary>
    /// cod. agente
    /// </summary>
    public short tb_codcage { get; set; }

    /// <summary>
    /// cod. vettore
    /// </summary>
    public short tb_codvett { get; set; }

    /// <summary>
    /// cod. approvvig.
    /// </summary>
    public short tb_codappr { get; set; }

    /// <summary>
    /// telefono cellulare
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? tb_cell { get; set; }

    /// <summary>
    /// Cod. anagrafica generale
    /// </summary>
    public int tb_codanag { get; set; }
}
