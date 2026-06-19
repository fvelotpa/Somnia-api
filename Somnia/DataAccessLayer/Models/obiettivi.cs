using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ob_codobi")]
[Table("obiettivi")]
public partial class obiettivi
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice obiettivo
    /// </summary>
    [Key]
    public int ob_codobi { get; set; }

    /// <summary>
    /// Status (A:attivo, N=annullato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_status { get; set; } = null!;

    /// <summary>
    /// Motivazione di stato
    /// </summary>
    public int ob_codmsta { get; set; }

    /// <summary>
    /// Cognome
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ob_cognome { get; set; } = null!;

    /// <summary>
    /// Nome
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ob_nome { get; set; } = null!;

    /// <summary>
    /// Azienda
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ob_azienda { get; set; } = null!;

    /// <summary>
    /// Cod. ruolo aziendale
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ob_codruaz { get; set; } = null!;

    /// <summary>
    /// Settore merceologico
    /// </summary>
    public int ob_codsetm { get; set; }

    /// <summary>
    /// Rag.sociale/descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ob_descr1 { get; set; } = null!;

    /// <summary>
    /// Rag.sociale/descrione (2.a parte)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ob_descr2 { get; set; }

    /// <summary>
    /// Tipo di trasmiss. messaggi preferita (S=e-mail, N=fax, W=winfax)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_usaem { get; set; } = null!;

    /// <summary>
    /// Rating di affidamento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ob_rating { get; set; }

    /// <summary>
    /// Cod. categoria
    /// </summary>
    public int ob_categ { get; set; }

    /// <summary>
    /// Cod. zona
    /// </summary>
    public int ob_zona { get; set; }

    /// <summary>
    /// Cod. Lingua
    /// </summary>
    public int ob_codling { get; set; }

    /// <summary>
    /// Indirizzo
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? ob_indir { get; set; }

    /// <summary>
    /// Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? ob_cap { get; set; }

    /// <summary>
    /// Citta&apos;/localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ob_citta { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ob_prov { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? ob_codfis { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? ob_pariva { get; set; }

    /// <summary>
    /// Stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ob_stato { get; set; }

    /// <summary>
    /// Num.telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ob_telef { get; set; }

    /// <summary>
    /// Num. fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ob_faxtlx { get; set; }

    /// <summary>
    /// telefono cellulare
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ob_cell { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? ob_email { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica certificata
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? ob_emailpec { get; set; }

    /// <summary>
    /// Indirizzo Web Server
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ob_website { get; set; }

    /// <summary>
    /// userid per sito web
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ob_webuid { get; set; }

    /// <summary>
    /// password per sito web
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ob_webpwd { get; set; }

    /// <summary>
    /// Coordinate geografiche - latitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? ob_latitud { get; set; }

    /// <summary>
    /// Coordinate geografiche - longitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? ob_longitud { get; set; }

    /// <summary>
    /// Classe sconto
    /// </summary>
    public short ob_clascon { get; set; }

    /// <summary>
    /// Cod.canale di vendita
    /// </summary>
    public short ob_codcana { get; set; }

    /// <summary>
    /// In lavorazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ob_inlavoraz { get; set; }

    /// <summary>
    /// Identificativo status commerciale
    /// </summary>
    public short ob_codstco { get; set; }

    /// <summary>
    /// cod. concorrente principale (-&gt;tabcptr)
    /// </summary>
    public short ob_codcptr { get; set; }

    /// <summary>
    /// cod. conto del partner -&gt;anagra
    /// </summary>
    public int ob_codpartn { get; set; }

    /// <summary>
    /// Cod. modalità acqusiiz. lead/opportun.
    /// </summary>
    public short ob_codperv { get; set; }

    /// <summary>
    /// Cod. campagna
    /// </summary>
    public short ob_codcamp { get; set; }

    /// <summary>
    /// Codice Classificazione clienti 1
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ob_codcla1 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti 2
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ob_codcla2 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti 3
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ob_codcla3 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti 4
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ob_codcla4 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti 5
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ob_codcla5 { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ob_note { get; set; }

    /// <summary>
    /// Note conto
    /// </summary>
    [Unicode(false)]
    public string? ob_note2 { get; set; }

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xtipo1 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xtipo2 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xtipo3 { get; set; } = null!;

    /// <summary>
    /// Descr. 1 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ob_xdescr1 { get; set; } = null!;

    /// <summary>
    /// Descr. 2 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ob_xdescr2 { get; set; } = null!;

    /// <summary>
    /// Descr. 3 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ob_xdescr3 { get; set; } = null!;

    /// <summary>
    /// Descr. 4 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ob_xdescr4 { get; set; } = null!;

    /// <summary>
    /// Descr. 5 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ob_xdescr5 { get; set; } = null!;

    /// <summary>
    /// Descr. 6 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ob_xdescr6 { get; set; } = null!;

    /// <summary>
    /// Descr. 7 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ob_xdescr7 { get; set; } = null!;

    /// <summary>
    /// Descr. 8 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ob_xdescr8 { get; set; } = null!;

    /// <summary>
    /// Descr. 9 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ob_xdescr9 { get; set; } = null!;

    /// <summary>
    /// Descr. 10 (30)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ob_xdescr10 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 1 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ob_xdesext1 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 2 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ob_xdesext2 { get; set; } = null!;

    /// <summary>
    /// Descr. estesa 3 (255)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ob_xdesext3 { get; set; } = null!;

    /// <summary>
    /// Memo 1
    /// </summary>
    [Unicode(false)]
    public string? ob_xmemo1 { get; set; }

    /// <summary>
    /// Memo 2
    /// </summary>
    [Unicode(false)]
    public string? ob_xmemo2 { get; set; }

    /// <summary>
    /// Data 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_xdata1 { get; set; }

    /// <summary>
    /// Data 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_xdata2 { get; set; }

    /// <summary>
    /// Data 3
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_xdata3 { get; set; }

    /// <summary>
    /// Data 4
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_xdata4 { get; set; }

    /// <summary>
    /// Data 5
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_xdata5 { get; set; }

    /// <summary>
    /// Numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ob_xnum1 { get; set; }

    /// <summary>
    /// Numerico 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ob_xnum2 { get; set; }

    /// <summary>
    /// Numerico 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ob_xnum3 { get; set; }

    /// <summary>
    /// Numerico 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ob_xnum4 { get; set; }

    /// <summary>
    /// Numerico 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ob_xnum5 { get; set; }

    /// <summary>
    /// Numerico 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ob_xnum6 { get; set; }

    /// <summary>
    /// Numerico 7
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ob_xnum7 { get; set; }

    /// <summary>
    /// Numerico 8
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ob_xnum8 { get; set; }

    /// <summary>
    /// Numerico 9
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ob_xnum9 { get; set; }

    /// <summary>
    /// Numerico 10
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ob_xnum10 { get; set; }

    /// <summary>
    /// check S/N 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcheck1 { get; set; } = null!;

    /// <summary>
    /// check S/N 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcheck2 { get; set; } = null!;

    /// <summary>
    /// check S/N 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcheck3 { get; set; } = null!;

    /// <summary>
    /// check S/N 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcheck4 { get; set; } = null!;

    /// <summary>
    /// check S/N 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcheck5 { get; set; } = null!;

    /// <summary>
    /// check S/N 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcheck6 { get; set; } = null!;

    /// <summary>
    /// check S/N 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcheck7 { get; set; } = null!;

    /// <summary>
    /// check S/N 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcheck8 { get; set; } = null!;

    /// <summary>
    /// check S/N 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcheck9 { get; set; } = null!;

    /// <summary>
    /// check S/N 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcheck10 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char) valore A B C D E F G H I L (10 valori max)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcombo1 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char) valore A B C D E (5 val max)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcombo2 { get; set; } = null!;

    /// <summary>
    /// Tipo (1 char) valore A B C D E F G H I L M N O P Q R S T U V (20 valori max)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_xcombo3 { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? ob_opnome { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ob_ultagg { get; set; }

    /// <summary>
    /// Codice lead
    /// </summary>
    public int ob_codlead { get; set; }

    /// <summary>
    /// Autorizzazione privacy
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_privacy { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_privacy2 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_privacy3 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_privacy4 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_privacy5 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ob_privacy6 { get; set; } = null!;

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_privacyscad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_privacy2scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_privacy3scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_privacy4scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_privacy5scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_privacy6scad { get; set; }

    /// <summary>
    /// Data acquisizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ob_dtaper { get; set; }
}
