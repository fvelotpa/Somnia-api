using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi statistiche qualità
/// </summary>
[PrimaryKey("tb_codtpsq", "codditt")]
[Table("tabtpsq")]
public partial class tabtpsq
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo statistica
    /// </summary>
    [Key]
    public short tb_codtpsq { get; set; }

    /// <summary>
    /// Descrizione tipo statistica
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string tb_destpsq { get; set; } = null!;

    /// <summary>
    /// Tipo statistica (C=collaudi, R=rapporti NC)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipostat { get; set; } = null!;

    /// <summary>
    /// Selezione livello 1
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string tb_campo1 { get; set; } = null!;

    /// <summary>
    /// Selezione livello 2
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string tb_campo2 { get; set; } = null!;

    /// <summary>
    /// Selezione livello 3
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string tb_campo3 { get; set; } = null!;

    /// <summary>
    /// Ordinamento livello 1 (1=cod, 2=des 3=qta ric 4=qta nconf)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ordinam1 { get; set; } = null!;

    /// <summary>
    /// Ordinamento livello 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ordinam2 { get; set; } = null!;

    /// <summary>
    /// Ordinamento livello 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ordinam3 { get; set; } = null!;

    /// <summary>
    /// Codice articolo iniziale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_codarti { get; set; }

    /// <summary>
    /// Codice articolo finale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_codartf { get; set; }

    /// <summary>
    /// Codice centro iniziale
    /// </summary>
    public short tb_codcenti { get; set; }

    /// <summary>
    /// Codice centro finale
    /// </summary>
    public short tb_codcentf { get; set; }

    /// <summary>
    /// Conto (fornit.) iniziale
    /// </summary>
    public int tb_contoi { get; set; }

    /// <summary>
    /// Conto (fornit) finale
    /// </summary>
    public int tb_contof { get; set; }

    /// <summary>
    /// Codice zona iniziale
    /// </summary>
    public short tb_codlivqi { get; set; }

    /// <summary>
    /// Codice zona finale
    /// </summary>
    public short tb_codlivqf { get; set; }

    /// <summary>
    /// Codice categoria iniziale
    /// </summary>
    public short tb_codtconi { get; set; }

    /// <summary>
    /// Codice categoria finale
    /// </summary>
    public short tb_codtconf { get; set; }

    /// <summary>
    /// Codice agente iniziale
    /// </summary>
    public short tb_codpcami { get; set; }

    /// <summary>
    /// Codice agente finale
    /// </summary>
    public short tb_codpcamf { get; set; }

    /// <summary>
    /// Agente 1 cliente iniziale
    /// </summary>
    public short tb_codclaqi { get; set; }

    /// <summary>
    /// Agente 1 cliente finale
    /// </summary>
    public short tb_codclaqf { get; set; }

    /// <summary>
    /// Agente 2 cliente iniziale
    /// </summary>
    public short tb_codtdifi { get; set; }

    /// <summary>
    /// Agente 2 cliente finale
    /// </summary>
    public short tb_codtdiff { get; set; }

    /// <summary>
    /// Gruppo merciologico iniziale
    /// </summary>
    public short tb_codgrui { get; set; }

    /// <summary>
    /// Gruppo merciologico finale
    /// </summary>
    public short tb_codgruf { get; set; }

    /// <summary>
    /// Sottogruppo merc. iniziale
    /// </summary>
    public short tb_codsgri { get; set; }

    /// <summary>
    /// Sottogruppo merc. finale
    /// </summary>
    public short tb_codsgrf { get; set; }

    /// <summary>
    /// Causale magazzino iniziale
    /// </summary>
    public short tb_codcaui { get; set; }

    /// <summary>
    /// Causale magazzino finale
    /// </summary>
    public short tb_codcauf { get; set; }

    /// <summary>
    /// Linea iniziale (articolo)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_famprodi { get; set; }

    /// <summary>
    /// Linea finale (articolo)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_famprodf { get; set; }

    /// <summary>
    /// Codice tip iniziale
    /// </summary>
    public short tb_codtipai { get; set; }

    /// <summary>
    /// Codice tip  finale
    /// </summary>
    public short tb_codtipaf { get; set; }

    /// <summary>
    /// Codice agente iniziale
    /// </summary>
    public short tb_codappri { get; set; }

    /// <summary>
    /// Codice agente finale
    /// </summary>
    public short tb_codapprf { get; set; }
}
