
(ns exp20
  (:import [java.util ArrayList HashMap]))

(println "Java Interoperability in Clojure")

(println "Absolute value:" (Math/abs -25))
(println "Square root:" (Math/sqrt 144))
(println "Current time:" (System/currentTimeMillis))

(def list1 (new ArrayList))
(def map1 (new HashMap))

(.add list1 "Apple")
(.add list1 "Banana")
(.add list1 "Mango")

(.put map1 "Name" "Ayush")
(.put map1 "Age" 22)

(println "\nJava ArrayList:" list1)
(println "Java HashMap:" map1)
(println "List size:" (.size list1))
(println "Map value:" (.get map1 "Name"))

(def clj-list (vec list1))
(def clj-map (into {} map1))

(println "\nClojure Vector:" clj-list)
(println "Clojure Map:" clj-map)

(def java-list (ArrayList. clj-list))
(def java-map (HashMap. clj-map))

(println "\nConverted Java List:" java-list)
(println "Converted Java Map:" java-map)
