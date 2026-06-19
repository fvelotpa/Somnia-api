using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "bv_anno", "bv_magaz", "bv_codage", "bv_codcfam", "bv_codart", "bv_conto", "bv_codgmer", "codditt")]
[Table("TTBUDVEN")]
public partial class TTBUDVEN
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    ///                   |EIALCF : 0 sempre
    /// </summary>
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Anno          |EIALCF : NON USATO (sempre zero)
    /// </summary>
    [Key]
    public short bv_anno { get; set; }

    /// <summary>
    /// Magazzino | EIALCF : 0=cliente 1=fornit (tipo conto)
    /// </summary>
    [Key]
    public short bv_magaz { get; set; }

    /// <summary>
    /// Cod. agente |EIALCF : NON USATO (sempre zero)
    /// </summary>
    [Key]
    public short bv_codage { get; set; }

    /// <summary>
    /// Cod. famiglia/linea  | EIALCF : V=vendite A=acquisti (tipo voce, clietne o fornitore, nell&apos;elenco)
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string bv_codcfam { get; set; } = null!;

    /// <summary>
    /// Cod. articolo  | EIALCF : partita iva del cliente/fornitore
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string bv_codart { get; set; } = null!;

    /// <summary>
    /// cod. cliente | EIALCF : codice cel cliente/fornitore (da moviva mi_contocf)
    /// </summary>
    [Key]
    public int bv_conto { get; set; }

    /// <summary>
    /// Cod. gruppo merc. | EIALCF : = 0 nonspuntato 1=spuntato, per  check di controllo dell&apos;utente
    /// </summary>
    [Key]
    public short bv_codgmer { get; set; }

    /// <summary>
    /// Prezzo unitario  |EIALCF : numero progressivo cli/forn
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? bv_prezzoun { get; set; }

    /// <summary>
    /// Quantità mese gennaio   | EIALCF : operazioni imponibili. imponibile
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese1 { get; set; }

    /// <summary>
    /// Valore mese gennaio       | EIALCF : operazioni imponibili, imposta afferente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese1 { get; set; }

    /// <summary>
    /// Quantità mese febbraio  | EIALCF : operazioni non imponibili
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese2 { get; set; }

    /// <summary>
    /// Valore mese febbraio      | EIALCF : operazioni esenti
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese2 { get; set; }

    /// <summary>
    /// Quantità mese marzo      | EIALCF : oper. impon con iva non esposta in  fattura
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese3 { get; set; }

    /// <summary>
    /// Valore mese marzo          | EIALCF : solo Fornit, oper. impon con registrazione non distinta di impon+ imposta (NON ANCORA GEST. In  GRIGLIA)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese3 { get; set; }

    /// <summary>
    /// Quantità mese aprile       | -EIALCF FLAGS 0/-1 : il campo bv_qtamese1 =0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese4 { get; set; }

    /// <summary>
    /// Valore mese aprile           | -EIALCF FLAGS 0/-1 : il campo bv_valmese1 =0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese4 { get; set; }

    /// <summary>
    /// Quantità mese maggio    | EIALCF : operazioni imponibili. imponibile Note variazione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese5 { get; set; }

    /// <summary>
    /// Valore mese maggio        | EIALCF : operazioni imponibili, imposta afferente Note di variazione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese5 { get; set; }

    /// <summary>
    /// Quantità mese giugno     | EIALCF : operazioni non imponibili Note di variazione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese6 { get; set; }

    /// <summary>
    /// Valore mese giugno         | EIALCF : operazioni esenti Note di variazione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese6 { get; set; }

    /// <summary>
    /// Quantità mese luglio        | EIALCF : oper. impon con iva non esposta in  fattura Note di variazione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese7 { get; set; }

    /// <summary>
    /// Valore mese luglio            | EIALCF : solo Fornit, oper. impon con registrazione non distinta di impon+ imposta Note di Var.  (NON ANCORA GEST. In  GRIGLIA)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese7 { get; set; }

    /// <summary>
    /// Quantità mese agosto     | -EIALCF FLAGS 0/-1 : il campo bv_qtamese2=0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese8 { get; set; }

    /// <summary>
    /// Valore mese agosto         | -EIALCF FLAGS 0/-1 : il campo bv_valmese2=0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese8 { get; set; }

    /// <summary>
    /// Quantità mese settembre| -EIALCF FLAGS 0/-1 : il campo bv_qtamese3=0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese9 { get; set; }

    /// <summary>
    /// Valore mese settembre    | -EIALCF FLAGS 0/-1 : il campo bv_valmese3=0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese9 { get; set; }

    /// <summary>
    /// Quantità mese ottobre    | -EIALCF FLAGS 0/-1 : il campo bv_qtamese5=0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese10 { get; set; }

    /// <summary>
    /// Valore mese ottobre        | -EIALCF FLAGS 0/-1 : il campo bv_valmese5=0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese10 { get; set; }

    /// <summary>
    /// Quantità mese novembre| -EIALCF FLAGS 0/-1 : il campo bv_qtamese6=0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese11 { get; set; }

    /// <summary>
    /// Valore mese novembre    | -EIALCF FLAGS 0/-1 : il campo bv_valmese6=0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese11 { get; set; }

    /// <summary>
    /// Quantità mese dicembre  | -EIALCF FLAGS 0/-1 : il campo bv_qtamese7=0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtamese12 { get; set; }

    /// <summary>
    /// Quantità mese febbraio   | -EIALCF FLAGS 0/-1 : il campo bv_valmese7=0 deriva da null -1=deriva da moviva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_valmese12 { get; set; }

    /// <summary>
    /// Quantità totale |EIALCF : 1 = partita iva corretta 0 = partita iva non corretta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtatot { get; set; }

    /// <summary>
    /// Valore totale    |EIALCF : 1 in tutti i rk (per contare cli/forn)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bv_valtot { get; set; }

    /// <summary>
    ///                         | EIALCF : contatore per ordinamanto record (ordine alfabetico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_perprovag { get; set; }
}
