using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Agenti
/// </summary>
[PrimaryKey("tb_codcage", "codditt")]
[Table("tabcage")]
public partial class tabcage
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice agente
    /// </summary>
    [Key]
    public short tb_codcage { get; set; }

    /// <summary>
    /// Nome agente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descage { get; set; }

    /// <summary>
    /// Cod. anagrafico del agente
    /// </summary>
    public int tb_codforn { get; set; }

    /// <summary>
    /// Tipo percentuali provv.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tiptab { get; set; } = null!;

    /// <summary>
    /// Tipo liquidazione provvigioni F=fatturato I=incassato M = maturato T=su incassato totale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tippro { get; set; } = null!;

    /// <summary>
    /// Giorni decorrenza provvigioni
    /// </summary>
    public short tb_giorni { get; set; }

    /// <summary>
    /// % di ritenuta di acconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perprra { get; set; }

    /// <summary>
    /// Codice tabella enasarco
    /// </summary>
    public short tb_codtben { get; set; }

    /// <summary>
    /// Percentuale su incassi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perinca { get; set; }

    /// <summary>
    /// Cod. causale incasso
    /// </summary>
    public short tb_codcaui { get; set; }

    /// <summary>
    /// Data aggiornamento periodo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datper { get; set; }

    /// <summary>
    /// Fatturato periodo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_fatper { get; set; }

    /// <summary>
    /// Provvigioni periodo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_proper { get; set; }

    /// <summary>
    /// Enasarco ditta periodo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_endtper { get; set; }

    /// <summary>
    /// Enasarco agente periodo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_enagper { get; set; }

    /// <summary>
    /// Provvigioni su incassi eseguiti periodo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_incaper { get; set; }

    /// <summary>
    /// Incassato periodo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cassper { get; set; }

    /// <summary>
    /// Data aggiornamento progressivi
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datpro { get; set; }

    /// <summary>
    /// Fatturato Progressivi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_fatpro { get; set; }

    /// <summary>
    /// Provvigioni Progressivi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_propro { get; set; }

    /// <summary>
    /// Enasarco ditta progressivi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_endtpro { get; set; }

    /// <summary>
    /// Enasarco agente progressivi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_enagpro { get; set; }

    /// <summary>
    /// Provvigioni su incassi eseguiti progressivi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_incapro { get; set; }

    /// <summary>
    /// Incassato progressivi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_casspro { get; set; }

    /// <summary>
    /// Minimale enasarco da recuperare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_minrecu { get; set; }

    /// <summary>
    /// Codice agente gerarch.superiore
    /// </summary>
    public short tb_codsup { get; set; }

    /// <summary>
    /// Data inizio mandato
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datiniz { get; set; }

    /// <summary>
    /// Data fine mandato
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datfin { get; set; }

    public short tb_agetipodir { get; set; }

    public short tb_agetipoind { get; set; }

    public short tb_livello { get; set; }

    /// <summary>
    /// Visibile dal modulo collegamento ad ecommerce S/N 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_webvis { get; set; } = null!;

    /// <summary>
    /// cod. lista selezionata (l&apos;agente può usare solo gli articoli contenuti in questa lista)
    /// </summary>
    public short tb_codlsel { get; set; }

    /// <summary>
    /// Codice Famiglia/linea (l&apos;agente può usare solo gli articoli appartenenti a questa famiglia)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_arfamprod { get; set; } = null!;

    /// <summary>
    /// Codice Gruppo Merceologico Codice Famiglia/linea (l&apos;agente può usare solo gli articoli appartenenti a questo gruppo)
    /// </summary>
    public short tb_argruppo { get; set; }

    /// <summary>
    /// Codice Sottogruppo Merceologico Codice Famiglia/linea (l&apos;agente può usare solo gli articoli appartenenti a questo sottogruppo)
    /// </summary>
    public short tb_arsotgru { get; set; }

    /// <summary>
    /// Cod. classificazione articolo 1
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_arcodcla1 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 2
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_arcodcla2 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 3
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_arcodcla3 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 4
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_arcodcla4 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 5
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_arcodcla5 { get; set; } = null!;

    /// <summary>
    /// Società di capitali S/N 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_socdicapitali { get; set; } = null!;
}
