using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Uffici unici
/// </summary>
[Table("tabunic")]
public partial class tabunic
{
    /// <summary>
    /// Codice ufficio unico
    /// </summary>
    [Key]
    public short tb_codunic { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desunic { get; set; }

    /// <summary>
    /// Codice effettivo ufficio del territorio
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_codufft { get; set; }

    /// <summary>
    /// Rilancio a relativo cod uff.unico se cod.eff.ufficio del territorio non previsto
    /// </summary>
    public short tb_rilufft { get; set; }

    /// <summary>
    /// Codice effettivo sez.staccata territorio
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_coduffx { get; set; }

    /// <summary>
    /// Rilancio a relativo cod uff.unico se cod.eff.sez.staccata territorio non previsto
    /// </summary>
    public short tb_riluffx { get; set; }

    /// <summary>
    /// Codice effettivo conservatoria
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_coduffc { get; set; }

    /// <summary>
    /// Rilancio a relativo cod uff.unico se cod.eff.conservatoria non previsto
    /// </summary>
    public short tb_riluffc { get; set; }

    /// <summary>
    /// Codice effettivo sez.staccata demanio
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_coduffs { get; set; }

    /// <summary>
    /// Rilancio a relativo cod uff.unico se cod.eff. sez.staccata demanio non previsto
    /// </summary>
    public short tb_riluffs { get; set; }

    /// <summary>
    /// Codice effettivo erariale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_coduffe { get; set; }

    /// <summary>
    /// Rilancio a relativo cod uff.unico se cod.eff. erariale non previsto
    /// </summary>
    public short tb_riluffe { get; set; }

    /// <summary>
    /// Codice effettivo ufficio unico delle entrate
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_coduffu { get; set; }

    /// <summary>
    /// Rilancio a relativo cod uff.unico se cod.eff. ufficio unico delle entrate non previsto
    /// </summary>
    public short tb_riluffu { get; set; }

    /// <summary>
    /// Codice effettivo imposte dirette
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_coduffi { get; set; }

    /// <summary>
    /// Rilancio a relativo cod uff.unico se cod.eff. imposte dirette non previsto
    /// </summary>
    public short tb_riluffi { get; set; }

    /// <summary>
    /// Codice effettivo registro
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_coduffr { get; set; }

    /// <summary>
    /// Rilancio a relativo cod uff.unico se cod.eff.  registro non previsto
    /// </summary>
    public short tb_riluffr { get; set; }

    /// <summary>
    /// Codice effettivo I.V.A.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_coduffv { get; set; }

    /// <summary>
    /// Rilancio a relativo cod uff.unico se cod.eff.  I.V.A. non previsto
    /// </summary>
    public short tb_riluffv { get; set; }

    /// <summary>
    /// Codice effettivo centro di servizio
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_coduffk { get; set; }

    /// <summary>
    /// Rilancio a relativo cod uff.unico se cod.eff. centro di servizio non previsto
    /// </summary>
    public short tb_riluffk { get; set; }
}
