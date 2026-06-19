using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe contratto assist.
/// </summary>
[PrimaryKey("nnr_numcontr", "nnr_rinnid", "nnr_riga", "codditt")]
[Table("nnmovctra")]
public partial class nnmovctra
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero contratto
    /// </summary>
    [Key]
    public int nnr_numcontr { get; set; }

    /// <summary>
    /// id rinnovo
    /// </summary>
    [Key]
    public int nnr_rinnid { get; set; }

    /// <summary>
    /// riga progressivo
    /// </summary>
    [Key]
    public int nnr_riga { get; set; }

    /// <summary>
    /// cod articolo del prodotto (modello)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string nnr_codart { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string nnr_matric { get; set; } = null!;

    /// <summary>
    /// Descriz. in fattura canone
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descanf { get; set; }

    /// <summary>
    /// qta (def. = 1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_quant { get; set; }

    /// <summary>
    /// importo canone in corso (se contratto a valori analitici) (è il rateo se..)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? nnr_canone { get; set; }

    /// <summary>
    /// importo canone in  futuro (se contratto a valori analitici) (NON SERVE)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? nnr_canonef { get; set; }

    /// <summary>
    /// data inizio validità riga contratto (decorrenza canone)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnr_datiniz { get; set; }

    /// <summary>
    /// data fine validità riga (scadenza validità canone)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnr_datdisd { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string nnr_fatturato { get; set; } = null!;

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short nnr_codiva { get; set; }

    /// <summary>
    /// cod. conto di CA
    /// </summary>
    public int nnr_contocontr { get; set; }

    /// <summary>
    /// Cod. Contropartita vend/acq.
    /// </summary>
    public short nnr_controp { get; set; }

    /// <summary>
    /// Perc. provvigioni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_provv { get; set; }

    /// <summary>
    /// Perc. 2.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_provv2 { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_vprovv { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_vprovv2 { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? nnr_note { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime nnr_ultagg { get; set; }

    /// <summary>
    /// nome operatore ultimo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string nnr_opnome { get; set; } = null!;

    /// <summary>
    /// Tipo riga (es. C=canone base, E=can. varaibili, ecc. a dispo utente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnr_tiporiga { get; set; } = null!;

    /// <summary>
    /// importo canone in corso relativo all&apos;anno (o al periodo del canone, se diverso dall&apos;anno)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_canonean { get; set; }

    /// <summary>
    /// riga del padre (se analitico...) (NON SERVE)
    /// </summary>
    public int nnr_rigapadre { get; set; }

    /// <summary>
    /// importo canone già fatturato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_canonefat { get; set; }

    /// <summary>
    /// cod articolo del canone (assistenza o noleggio)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? nnr_cartcanas { get; set; }

    /// <summary>
    /// prezzo unitario canone (determina,  moltiplicato per la qta , nnr_canonean)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnr_prezzoun { get; set; }

    /// <summary>
    /// 1.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_scont1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_scont2 { get; set; }

    /// <summary>
    /// 3.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_scont3 { get; set; }

    /// <summary>
    /// 4.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_scont4 { get; set; }

    /// <summary>
    /// 5.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_scont5 { get; set; }

    /// <summary>
    /// 6.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_scont6 { get; set; }

    /// <summary>
    /// num. contatore 1 delimitatore scaglione  1/2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_contsc1 { get; set; }

    /// <summary>
    /// num. contatore 2 delimitatore scaglione  1/2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_contsc2 { get; set; }

    /// <summary>
    /// num. contatore 3 delimitatore scaglione  1/2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_contsc3 { get; set; }

    /// <summary>
    /// num. contatore 4 delimitatore scaglione  1/2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_contsc4 { get; set; }

    /// <summary>
    /// prezzo copia / conattore 1 scaglione 1
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnr_przcont1_1 { get; set; }

    /// <summary>
    /// prezzo copia / conattore 2 scaglione 1
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnr_przcont1_2 { get; set; }

    /// <summary>
    /// prezzo copia / conattore 3 scaglione 1
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnr_przcont1_3 { get; set; }

    /// <summary>
    /// prezzo copia / conattore 4 scaglione 1
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnr_przcont1_4 { get; set; }

    /// <summary>
    /// prezzo copia / conattore 1 scaglione 2
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnr_przcont2_1 { get; set; }

    /// <summary>
    /// prezzo copia / conattore 2 scaglione 2
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnr_przcont2_2 { get; set; }

    /// <summary>
    /// prezzo copia / conattore 3 scaglione 2
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnr_przcont2_3 { get; set; }

    /// <summary>
    /// prezzo copia / conattore 4 scaglione 2
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnr_przcont2_4 { get; set; }

    /// <summary>
    /// Importo Riscatto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_vriscat { get; set; }

    /// <summary>
    /// Durante la generazione automatica dei rinnovi successivi, solo le righe con &apos;Ricorsivo&apos; = &apos;S&apos; saranno riportate nei rinnovi generati
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnr_ricorsivo { get; set; } = null!;

    /// <summary>
    /// Riga di anticipo (non può essere ricorsiva)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnr_anticipo { get; set; } = null!;

    /// <summary>
    /// Importo provv. 3.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_vprovv3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_vprovv4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_vprovv5 { get; set; }

    /// <summary>
    /// Perc. 3.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_provv3 { get; set; }

    /// <summary>
    /// Perc. 4.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_provv4 { get; set; }

    /// <summary>
    /// Perc. 5.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_provv5 { get; set; }
}
