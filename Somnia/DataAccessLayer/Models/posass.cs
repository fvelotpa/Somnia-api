using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Posizioni assistenza
/// </summary>
[PrimaryKey("pa_codpa", "codditt")]
[Table("posass")]
public partial class posass
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. posizione assist.
    /// </summary>
    [Key]
    public int pa_codpa { get; set; }

    /// <summary>
    /// Cod. cliente
    /// </summary>
    public int pa_conto { get; set; }

    /// <summary>
    /// Cod. tipo posiz. (1=ass.utente; 2=dealer; 3=support-dealer 4=partner 5=partner-integrator 6=developer 7=full-dev. 0=non in ass)
    /// </summary>
    public short pa_tipo { get; set; }

    /// <summary>
    /// Tipo software
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string pa_tiposw { get; set; } = null!;

    /// <summary>
    /// Num. matricola software
    /// </summary>
    public int pa_matric { get; set; }

    /// <summary>
    /// Moduli (SNSN ecc.)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string pa_moduli { get; set; } = null!;

    /// <summary>
    /// Data inizio posiz.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pa_datini { get; set; }

    /// <summary>
    /// Mesi durata posizione
    /// </summary>
    public short pa_mesi { get; set; }

    /// <summary>
    /// Data decorrenza posiz.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pa_dtdeco { get; set; }

    /// <summary>
    /// Data scadenza posiz
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pa_datsca { get; set; }

    /// <summary>
    /// Status posiz. assist. : 1=in corso 2=sospeso 3=scaduto 4 = disdetto
    /// </summary>
    public short pa_status { get; set; }

    /// <summary>
    /// Num. max di incidents telefonici concesso
    /// </summary>
    public short pa_maxinctel { get; set; }

    /// <summary>
    /// Num. max di incidents e-mail concesso
    /// </summary>
    public short pa_maxincem { get; set; }

    /// <summary>
    /// Corsi partecipati (SNSN ecc.)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string pa_corsi { get; set; } = null!;

    /// <summary>
    /// Data disdetta posiz
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pa_datdisd { get; set; }
}
